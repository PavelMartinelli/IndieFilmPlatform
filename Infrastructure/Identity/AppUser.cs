using Domain.Enum;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity;

public class AppUser : IdentityUser<Guid>
{
    public string FullName  { get; set; }
    public UserRole Role { get; set; }
    public DateTime Birthday { get; set; }
    public DateTime RegisteredAt { get; set; }
}