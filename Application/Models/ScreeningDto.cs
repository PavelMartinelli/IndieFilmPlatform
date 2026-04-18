namespace WebAPI.DTO;

public record ScreeningDto(
    Guid Id,
    string Venue, 
    DateTime StartTime, 
    string? TicketUrl, 
    string? Address);