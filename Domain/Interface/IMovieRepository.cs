using Domain.Entitie;

namespace Domain.Interface;

public interface IMovieRepository : IRepository<Movie>
{
    public Task<IEnumerable<Movie>> GetByCreatorIdAsync(Guid creatorId);
    public Task<IEnumerable<Movie>> GetPublishedAsync();
    Task<Dictionary<Guid, double>> GetAverageRatingsAsync();
}