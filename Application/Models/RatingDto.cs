namespace WebAPI.DTO;

public record RatingDto(
    Guid UserId, 
    string UserName, 
    int Score, 
    DateTime RatedAt
    );