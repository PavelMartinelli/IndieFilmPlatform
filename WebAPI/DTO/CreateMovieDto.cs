namespace WebAPI.DTO;

public class CreateMovieDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int Year { get; set; }
    public int DurationMinutes { get; set; }
    public IFormFile? Poster { get; set; }
    public string? VideoUrl { get; set; }
}