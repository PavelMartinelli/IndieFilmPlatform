using Domain.Entitie;
using Domain.Interface;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class SubscriptionRepository : Repository<Subscription>, ISubscriptionRepository
{
    public SubscriptionRepository(AppDbContext context) : base(context)
    { }

    public async Task<bool> ExistsAsync(Guid movieId, Guid userId, CancellationToken cancellationToken)
    {
        return await _context.Subscriptions.AnyAsync(
            s => s.MovieId == movieId && s.UserId == userId,
            cancellationToken);
    }
}