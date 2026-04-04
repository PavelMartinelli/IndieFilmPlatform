using Domain.Abstractions;

namespace Domain.Entitie;

public class Subscription : Entity<Guid>
{
    public Guid MovieId { get; private set; }
    public Movie Movie { get; private set; }
    public Guid UserId { get; private set; }
    public User User { get; private set; }
    public DateTime SubscribedAt { get; private set; }
    
    private Subscription(Guid id, Guid movieId, Guid userId, DateTime subscribedAt)
        : base(id)
    {
        MovieId = movieId;
        UserId = userId;
        SubscribedAt = subscribedAt;
    }
    
    public static Subscription Create(Guid movieId, Guid userId)
    {
        if (movieId == Guid.Empty)
            throw new ArgumentException("MovieId cannot be empty", nameof(movieId));
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId cannot be empty", nameof(userId));

        return new Subscription(
            Guid.NewGuid(),
            movieId,
            userId,
            DateTime.UtcNow
        );
    }
}
