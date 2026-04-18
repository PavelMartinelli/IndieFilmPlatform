using Infrastructure.Identity;

namespace Application.Interfaces;

public interface IJwtTokenService
{
    public string GenerateAccessToken(AppUser user, IList<string> roles);
    public string GenerateRefreshToken(Guid userId, out string tokenId);
    public Task<(string accessToken, string refreshToken)> GenerateTokenPairAsync(AppUser user, IList<string> roles, CancellationToken cancellationToken = default);
    public Task<(bool isValid, Guid userId, string tokenId)> ValidateRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    public Task RevokeRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    public Task RevokeAllUserRefreshTokensAsync(Guid userId, CancellationToken cancellationToken = default);
}