using System.Runtime.CompilerServices;
using Domain.Entitie;
using Domain.Interface;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class MovieRepository : Repository<Movie>, IMovieRepository
{
    public MovieRepository(AppDbContext context) : base(context)
    {
    }

    public async IAsyncEnumerable<Movie> GetByCreatorIdAsync(
        Guid creatorId,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var query = _context.Movies
            .Where(m => m.CreatorId == creatorId)
            .AsAsyncEnumerable();

        await foreach (var movie in query.WithCancellation(cancellationToken))
            yield return movie;
    }

    public async IAsyncEnumerable<Movie> GetPublishedAsync(
        int skip, int take,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var query = _context.Movies
            .Where(m => m.IsPublished)
            .OrderByDescending(m => m.CreatedAt)
            .Skip(skip)
            .Take(take)
            .AsAsyncEnumerable();

        await foreach (var movie in query.WithCancellation(cancellationToken))
            yield return movie;
    }



    public async Task<Dictionary<Guid, double>> GetAverageRatingsAsync(
        IEnumerable<Guid> movieIds, 
        CancellationToken cancellationToken = default)
    {
        var query = _context.Ratings
            .Where(r => movieIds.Contains(r.MovieId))
            .GroupBy(r => r.MovieId)
            .Select(g => new { MovieId = g.Key, Average = g.Average(r => r.Score.Value) });

        return await query.ToDictionaryAsync(
            k => k.MovieId,
            v => v.Average,
            cancellationToken);
    }
    
    public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken)
        => await _context.Movies.CountAsync(m => m.IsPublished, cancellationToken);
}