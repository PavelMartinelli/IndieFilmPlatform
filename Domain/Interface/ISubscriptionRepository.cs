using Domain.Entitie;

namespace Domain.Interface;

public interface ISubscriptionRepository : IRepository<Subscription>
{
    Task<bool> ExistsAsync(Guid movieId, Guid userId, CancellationToken cancellationToken);
}