using Domain.Abstractions;

namespace Domain.Entitie;

public class Screening : Entity<Guid>
{
    public Guid MovieId { get; private set; }
    public Movie Movie { get; private set; }
    public string Venue { get; private set; }
    public DateTime StartTime { get; private set; }
    public string? TicketUrl { get; private set; }
    public string? Address { get; private set; }
    
    private Screening(Guid id, Guid movieId, string venue, DateTime startTime, 
        string? ticketUrl, string? address)
        : base(id)
    {
        MovieId = movieId;
        Venue = venue ?? throw new ArgumentNullException(nameof(venue));
        StartTime = startTime;
        TicketUrl = ticketUrl;
        Address = address;
    }
    
    public static Screening Create(Guid movieId, string venue, DateTime startTime, 
        string? ticketUrl = null, string? address = null)
    {
        if (movieId == Guid.Empty)
            throw new ArgumentException("MovieId cannot be empty", nameof(movieId));
        if (string.IsNullOrWhiteSpace(venue))
            throw new ArgumentException("Venue cannot be empty", nameof(venue));
        if (startTime == default)
            throw new ArgumentException("StartTime is not valid", nameof(startTime));

        return new Screening(
            Guid.NewGuid(),
            movieId,
            venue,
            startTime,
            ticketUrl,
            address
        );
    }
}