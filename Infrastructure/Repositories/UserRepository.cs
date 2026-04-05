using Domain.Entitie;
using Domain.Interface;
using Infrastructure.Data;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Repositories;

public class UserRepository: IUserRepository
{
    private readonly UserManager<AppUser> _userManager;

    public UserRepository(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }
    
    private User? MapToDomain(AppUser? appUser)
    {
        if (appUser == null) return null;

        return User.Create(
            appUser.Id,
            appUser.Email,
            appUser.FullName,
            appUser.Role,
            appUser.RegisteredAt,
            appUser.Birthday
        );
    }

     public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var appUser = await _userManager.FindByIdAsync(id.ToString());
        return MapToDomain(appUser);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var appUser = await _userManager.FindByEmailAsync(email);
        return MapToDomain(appUser);
    }

    public async Task AddAsync(User user, string password, CancellationToken cancellationToken = default)
    {
        var appUser = new AppUser
        {
            Id = user.Id,
            UserName = user.Email,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role,
            RegisteredAt = user.RegisteredAt,
            Birthday = user.Birthday ?? DateTime.MinValue
        };

        var result = await _userManager.CreateAsync(appUser, password);
        if (!result.Succeeded)
            throw new InvalidOperationException($"Failed to create user: {string.Join(", ", result.Errors)}");
    }

    public async Task UpdateAsync(User user)
    {
        var appUser = await _userManager.FindByIdAsync(user.Id.ToString());
        if (appUser == null)
            throw new InvalidOperationException($"User with id {user.Id} not found");
        
        appUser.FullName = user.FullName;
        appUser.Birthday = user.Birthday ?? DateTime.MinValue;
        appUser.Role = user.Role;

        var result = await _userManager.UpdateAsync(appUser);
        if (!result.Succeeded)
            throw new InvalidOperationException($"Failed to update user: {string.Join(", ", result.Errors)}");
        
    }

    public async Task DeleteAsync(User user)
    {
        var appUser = await _userManager.FindByIdAsync(user.Id.ToString());
        if (appUser == null)
            throw new InvalidOperationException($"User with id {user.Id} not found");

        var result = await _userManager.DeleteAsync(appUser);
        if (!result.Succeeded)
            throw new InvalidOperationException($"Failed to delete user: {string.Join(", ", result.Errors)}");
    }
}