using Domain.Abstractions;
using Domain.ValueObject;

namespace Domain.Entitie;

public class FestivalParticipation: Entity<Guid>
{
    public Guid MovieId { get; set; }
    public Movie Movie { get; set; }
    
    public string Festivalname { get; set; }
    public Year Year { get; set; }
    public string? Award { get; private set; }
    public string? Category { get; private set; }
    
    private FestivalParticipation(Guid id, Guid movieId,
        string festivalname, Year year, string? award,
        string? category) : base(id)
    {
        MovieId = movieId;
        Festivalname = festivalname ?? throw new ArgumentNullException(nameof(festivalname));
        Year = year;
        Award = award;
        Category = category;
    }
    protected FestivalParticipation() : base(Guid.NewGuid())
    { }
    
    public static FestivalParticipation Create(Guid movieId, string festivalName, Year year,
        string? award = null, string? category = null)
    {
        if (movieId == Guid.Empty)
            throw new ArgumentException("MovieId cannot be empty", nameof(movieId));
        if (string.IsNullOrWhiteSpace(festivalName))
            throw new ArgumentException("FestivalName cannot be empty", nameof(festivalName));

        return new FestivalParticipation(
            Guid.NewGuid(),
            movieId,
            festivalName,
            year,
            award,
            category
        );
    }
}