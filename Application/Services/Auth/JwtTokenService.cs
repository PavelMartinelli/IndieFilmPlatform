using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.Interfaces;
using Domain.Entitie;
using Domain.Interface;
using Infrastructure.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services.Auth;

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _jwtSettings;
    private readonly SigningCredentials _signingCredentials;
    private readonly JwtSecurityTokenHandler _tokenHandler;
    private readonly TokenValidationParameters _tokenValidationParameters;
    private readonly IRefreshTokenRepository _refreshTokenRepo;

    public JwtTokenService(
        IOptions<JwtSettings> jwtSettings,
        SigningCredentials signingCredentials,
        JwtSecurityTokenHandler tokenHandler,
        TokenValidationParameters tokenValidationParameters,
        IRefreshTokenRepository refreshTokenRepo)
    {
        _jwtSettings = jwtSettings.Value;
        _signingCredentials = signingCredentials;
        _tokenHandler = tokenHandler;
        _tokenValidationParameters = tokenValidationParameters;
        _refreshTokenRepo = refreshTokenRepo;
    }


    public string GenerateAccessToken(AppUser user, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Name, user.UserName ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        
        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings
                .AccessTokenExpirationMinutes),
            signingCredentials: _signingCredentials
        );

        return _tokenHandler.WriteToken(token);
    }

    public string GenerateRefreshToken(Guid userId, out string tokenId)
    {
        tokenId = Guid.NewGuid().ToString();
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new("type", "refresh"),
            new(JwtRegisteredClaimNames.Jti, tokenId),
            new(JwtRegisteredClaimNames.Iat,
                new DateTimeOffset(DateTime.UtcNow)
                    .ToUnixTimeSeconds()
                    .ToString(),
                ClaimValueTypes.Integer64)
        };

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
            signingCredentials: _signingCredentials
        );

        return _tokenHandler.WriteToken(token);
    }

    public async Task<(string accessToken, string refreshToken)> GenerateTokenPairAsync(AppUser user,
        IList<string> roles, CancellationToken cancellationToken = default)
    {
        var accessToken = GenerateAccessToken(user, roles);
        var refreshToken = GenerateRefreshToken(user.Id, out var tokenId);

        var refreshTokenEntity = new RefreshToken
        {
            TokenId = tokenId,
            UserId = user.Id,
            ExpiryDate = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
            CreatedAt = DateTime.UtcNow,
            RevokedAt = null
        };
        await _refreshTokenRepo.AddAsync(refreshTokenEntity,
            cancellationToken);

        return (accessToken, refreshToken);
    }

    public async Task<(bool isValid, Guid userId, string tokenId)> ValidateRefreshTokenAsync(string refreshToken,
            CancellationToken cancellationToken = default)
    {
        try
        {
            _tokenHandler.ValidateToken(refreshToken, _tokenValidationParameters, out var validatedToken);
            if (validatedToken is not JwtSecurityToken jwtToken)
                return (false, Guid.Empty, null);

            var typeClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "type");
            if (typeClaim?.Value != "refresh")
                return (false, Guid.Empty, null);

            var userIdClaim = jwtToken.Claims
                .FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)
                ?.Value;
            var tokenId = jwtToken.Claims
                .FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti)
                ?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || string.IsNullOrEmpty(tokenId))
                return (false, Guid.Empty, null);

            if (!Guid.TryParse(userIdClaim, out var userId))
                return (false, Guid.Empty, null);

            var storedToken = await _refreshTokenRepo.GetByTokenIdAsync(tokenId, cancellationToken);
            if (storedToken == null || storedToken.RevokedAt != null || storedToken.UserId != userId)
                return (false, Guid.Empty, null);

            return (true, userId, tokenId);
        }
        catch
        {
            return (false, Guid.Empty, null);
        }
    }

    public async Task RevokeRefreshTokenAsync(string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var (isValid, _, tokenId) = await ValidateRefreshTokenAsync(refreshToken, cancellationToken);
        if (!isValid) 
            return;

        var storedToken = await _refreshTokenRepo.GetByTokenIdAsync(tokenId, cancellationToken);
        if (storedToken != null && storedToken.RevokedAt == null)
        {
            storedToken.RevokedAt = DateTime.UtcNow;
            await _refreshTokenRepo.UpdateAsync(storedToken);
        }
    }

    public async Task RevokeAllUserRefreshTokensAsync(Guid userId,
        CancellationToken cancellationToken = default)
    {
        await _refreshTokenRepo.RevokeAllForUserAsync(userId,
            cancellationToken);
    }
}

