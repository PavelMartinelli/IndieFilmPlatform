using Domain.Abstractions;
using Domain.ValueObject;

namespace Domain.Entitie;

public class Movie : Entity<Guid>, IAggregateRoot
{ 
    public string Title { get; private set; }
    public string Description {get; private set;}
    public Year Year { get; private set; }
    
    public int DurationMinutes {get; private set;}
    public string? PosterUrl { get; private set; }
    public string? TrailerUrl {get; private set;}
    public string? VideoUrl {get; private set;}
    public bool IsPublished {get; private set;}
    public DateTime CreatedAt { get; private set; }
    
    public Guid CreatorId { get; private set; }
    
    public IReadOnlyCollection<Screening> Screenings => _screenings.AsReadOnly();
    public IReadOnlyCollection<FestivalParticipation> FestivalParticipations => _festivalParticipations.AsReadOnly();
    public IReadOnlyCollection<Rating> Ratings => _ratings.AsReadOnly();
    public IReadOnlyCollection<Subscription> Subscriptions => _subscriptions.AsReadOnly();
    
    private readonly List<Screening> _screenings = [];
    private readonly List<FestivalParticipation> _festivalParticipations = [];
    private readonly List<Rating> _ratings = [];
    private readonly List<Subscription> _subscriptions = [];
    
    private Movie(Guid id, string title, string description, Year year, int durationMinutes,
        string? posterUrl, string? trailerUrl, string? videoUrl,
        Guid creatorId, DateTime createdAt)
        : base(id)
    {
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Year = year;
        DurationMinutes = durationMinutes;
        PosterUrl = posterUrl;
        TrailerUrl = trailerUrl;
        VideoUrl = videoUrl;
        IsPublished = false;
        CreatorId = creatorId;
        CreatedAt = createdAt;
    }
    protected Movie() : base(Guid.NewGuid())
    { }
    
    
    public static Movie Create(string title, string description, Year year, int durationMinutes,
        Guid creatorId, string? posterUrl = null, string? trailerUrl = null, string? videoUrl = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty", nameof(description));
        if (durationMinutes <= 0)
            throw new ArgumentException("Duration must be positive", nameof(durationMinutes));
        if (creatorId == Guid.Empty)
            throw new ArgumentException("CreatorId cannot be empty", nameof(creatorId));
        
        return new Movie(
            Guid.NewGuid(),
            title,
            description,
            year,
            durationMinutes,
            posterUrl,
            trailerUrl,
            videoUrl,
            creatorId,
            DateTime.UtcNow
        );
    }
    
    public void UpdateDetails(string title, string description, Year year, int durationMinutes)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty", nameof(description));
        if (durationMinutes <= 0)
            throw new ArgumentException("Duration must be positive", nameof(durationMinutes));
        
        Title = title;
        Description = description;
        Year = year;
        DurationMinutes = durationMinutes;
    }
    
    public void SetPosterUrl(string? posterUrl)
    {
        throw new NotImplementedException();
    }
    
    public void SetVideoUrl(string? videoUrl)
    {
        throw new NotImplementedException();
    }
    
    public void Publish()
    {
        throw new NotImplementedException();
    }
    
    public void AddScreening(Screening screening)
    {
        throw new NotImplementedException();
    }
    
    public void AddFestivalParticipation(FestivalParticipation participation)
    {
        throw new NotImplementedException();
    }
}