using System.Runtime.CompilerServices;
using Domain.Entitie;

namespace Domain.Interface;

public interface IMovieRepository : IRepository<Movie>
{
    public IAsyncEnumerable<Movie> GetByCreatorIdAsync(Guid creatorId, CancellationToken cancellationToken);
    public IAsyncEnumerable<Movie> GetPublishedAsync(int skip, int take, CancellationToken cancellationToken);
    Task<Dictionary<Guid, double>> GetAverageRatingsAsync(IEnumerable<Guid> movieIds, 
        CancellationToken cancellationToken = default);
    
    Task<int> GetTotalCountAsync(CancellationToken cancellationToken);
}