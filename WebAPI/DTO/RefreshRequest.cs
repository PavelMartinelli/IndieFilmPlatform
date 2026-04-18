namespace Application.DTO;

public record RefreshRequest
{
    public string RefreshToken { get; set; }
}