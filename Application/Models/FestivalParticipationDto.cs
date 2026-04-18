namespace WebAPI.DTO;

public record FestivalParticipationDto(
    Guid Id, 
    string FestivalName, 
    int Year, 
    string? Award, 
    string? Category
    );