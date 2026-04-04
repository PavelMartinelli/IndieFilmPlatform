using Domain.Entitie;

namespace Domain.Interface;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
}