using Domain.Abstractions;
using Domain.ValueObject;

namespace Domain.Entitie;

public class Rating : Entity<Guid>
{
    public Guid MovieId { get; private set; }
    public Movie Movie { get; private set; }
    public Guid UserId { get; private set; }
    public RatingValue Score { get; private set; }
    public DateTime RatedAt { get; private set; }
    
    private Rating(Guid id, Guid movieId, Guid userId, RatingValue score, DateTime ratedAt)
        : base(id)
    {
        MovieId = movieId;
        UserId = userId;
        Score = score;
        RatedAt = ratedAt;
    }
    protected Rating() : base(Guid.NewGuid())
    { }
    
    public static Rating Create(Guid movieId, Guid userId, RatingValue score)
    {
        if (movieId == Guid.Empty)
            throw new ArgumentException("MovieId cannot be empty", nameof(movieId));
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId cannot be empty", nameof(userId));

        return new Rating(
            Guid.NewGuid(),
            movieId,
            userId,
            score,
            DateTime.UtcNow
        );
    }
}