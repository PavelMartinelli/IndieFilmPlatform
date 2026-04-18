using Application.DTO;
using Application.Interfaces;
using Domain.Enum;
using Domain.Interface;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RefreshRequest = Application.DTO.RefreshRequest;
using RegisterRequest = Application.DTO.RegisterRequest;
using LoginRequest = Application.DTO.LoginRequest;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthController(
        UserManager<AppUser> userManager,
        IUserRepository userRepository,
        IJwtTokenService jwtTokenService)
    {
        _userManager = userManager;
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<TokenResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
            return BadRequest(new { message = "User with this email already exists" });
        
        var role = request.Role ?? UserRole.Viewer;
        
        var user = Domain.Entitie.User.Register(
            email: request.Email,
            fullName: request.FullName,
            role: role,
            registeredAt: DateTime.UtcNow,
            birthday: request.Birthday ?? DateTime.MinValue
        );
        
        await _userRepository.AddAsync(user, request.Password, cancellationToken);
        
        var appUser = await _userManager.FindByEmailAsync(request.Email);
        if (appUser == null)
            throw new InvalidOperationException("User creation failed");
        
        var roles = new List<string> { appUser.Role.ToString() };
        
        var tokens = await _jwtTokenService.GenerateTokenPairAsync(appUser, roles, cancellationToken);
        return Ok(new TokenResponse(tokens));
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var appUser = await _userManager.FindByEmailAsync(request.Email);
        if (appUser == null)
            return Unauthorized(new { message = "Invalid email or password" });
        
        var isPasswordValid = await _userManager.CheckPasswordAsync(appUser, request.Password);
        if (!isPasswordValid)
            return Unauthorized(new { message = "Invalid email or password" });
        
        var roles = new List<string> { appUser.Role.ToString() };
        
        var tokens = await _jwtTokenService.GenerateTokenPairAsync(appUser, roles, cancellationToken);

        return Ok(new TokenResponse(tokens));
    }

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<TokenResponse>> Refresh(RefreshRequest request, CancellationToken cancellationToken)
    {
        var (isValid, userId, _) = await _jwtTokenService.ValidateRefreshTokenAsync(request.RefreshToken, cancellationToken);
        if (!isValid)
            return Unauthorized(new { message = "Invalid or expired refresh token" });

        await _jwtTokenService.RevokeRefreshTokenAsync(request.RefreshToken, cancellationToken);
        
        var appUser = await _userManager.FindByIdAsync(userId.ToString());
        if (appUser == null)
            return Unauthorized(new { message = "User not found" });
        
        var roles = new List<string> { appUser.Role.ToString() };
        var newTokens = await _jwtTokenService.GenerateTokenPairAsync(appUser, roles, cancellationToken);
        
        return Ok(new TokenResponse(newTokens));
    }

    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout([FromBody] RefreshRequest request, CancellationToken cancellationToken)
    {
        await _jwtTokenService.RevokeRefreshTokenAsync(request.RefreshToken, cancellationToken);
        return NoContent();
    }
}