namespace WebAPI.DTO;

public record MovieDto(
    Guid Id,
    string Title,
    int Year,
    string? PosterUrl,
    double AverageRating
);