using System.Security.Claims;
using Application.Interfaces;
using Domain.Enum;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserManager<AppUser>? _userManager;

    public CurrentUserService(
        IHttpContextAccessor httpContextAccessor,
        UserManager<AppUser>? userManager = null)
    {
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
    }

    public Guid? UserId
    {
        get
        {
            var userIdClaim = _httpContextAccessor
                .HttpContext?
                .User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdClaim))
                return null;

            return Guid.TryParse(userIdClaim, out var guid) ? guid : null;
        }
    }

    public UserRole? Role
    {
        get
        {
            var roleClaim = _httpContextAccessor
                .HttpContext?
                .User?
                .FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(roleClaim))
                return null;

            return Enum.TryParse<UserRole>(roleClaim, true, out var role)
                ? role
                : null;
        }
    }

    public bool IsAuthenticated
        => _httpContextAccessor
            .HttpContext?
            .User?
            .Identity?
            .IsAuthenticated == true;
}