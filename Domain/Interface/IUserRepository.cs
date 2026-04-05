using Domain.Entitie;

namespace Domain.Interface;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task AddAsync(User user, string password, CancellationToken cancellationToken = default);
    Task UpdateAsync(User user);
    Task DeleteAsync(User user);
}