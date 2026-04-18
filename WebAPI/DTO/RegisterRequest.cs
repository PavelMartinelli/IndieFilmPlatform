using Domain.Enum;

namespace Application.DTO;

public record RegisterRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string FullName { get; set; }
    public UserRole? Role { get; set; }
    public DateTime? Birthday { get; set; }
}