using Domain.Entitie;
using Domain.Interface;

namespace Infrastructure.Repositories;

public class MovieRepository: IMovieRepository
{
    public Task<Movie?> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task AddAsync(Movie entity)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Movie entity)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(Movie entity)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Movie>> GetByCreatorIdAsync(Guid creatorId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Movie>> GetPublishedAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Dictionary<Guid, double>> GetAverageRatingsAsync()
    {
        throw new NotImplementedException();
    }
}