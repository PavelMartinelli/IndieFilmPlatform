using Domain.Entitie;
using Domain.Interface;

namespace Infrastructure.Repositories;

public class SubscriptionRepository : ISubscriptionRepository
{
    public Task<Subscription?> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task AddAsync(Subscription entity)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Subscription entity)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(Subscription entity)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsAsync(Guid movieId, Guid userId)
    {
        throw new NotImplementedException();
    }
}