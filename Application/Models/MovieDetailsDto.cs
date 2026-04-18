namespace WebAPI.DTO;

public record MovieDetailsDto(
    Guid Id,
    string Title,
    string Description,
    int Year,
    int DurationMinutes,
    string? PosterUrl,
    string? VideoUrl,
    string? TrailerUrl,
    bool IsPublished,
    Guid CreatorId,
    string CreatorName,
    double AverageRating,
    bool IsSubscribed,
    IEnumerable<ScreeningDto> Screenings,
    IEnumerable<FestivalParticipationDto> Festivals,
    IEnumerable<RatingDto> Ratings
);