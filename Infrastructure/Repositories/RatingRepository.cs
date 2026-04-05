using Domain.Entitie;
using Domain.Interface;

namespace Infrastructure.Repositories;

public class RatingRepository : IRatingRepository
{
    public Task<Rating?> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task AddAsync(Rating entity)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Rating entity)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(Rating entity)
    {
        throw new NotImplementedException();
    }
}