using Domain.Abstractions;
using Domain.Enum;

namespace Domain.Entitie;

public class User: Entity<Guid>, IAggregateRoot
{
    public string Email { get; private set; }
    public string FullName { get; private set; }
    public UserRole Role { get; private set; }
    public DateTime RegisteredAt { get; init; }
    public DateTime? Birthday { get; init; }
    
    public IReadOnlyCollection<Movie> Movies => _movies.AsReadOnly();
    public IReadOnlyCollection<Rating> Ratings => _ratings.AsReadOnly();
    public IReadOnlyCollection<Subscription> Subscriptions => _subscriptions.AsReadOnly();

    private readonly List<Movie> _movies = [];
    private readonly List<Rating> _ratings = [];
    private readonly List<Subscription> _subscriptions = [];
    
    private User(Guid id, string email, string fullName, UserRole role, DateTime registeredAt, DateTime? birthday) : base(id)
    {
        Email = email;
        FullName = fullName;
        Role = role;
        RegisteredAt = registeredAt;
        Birthday = birthday;
    }

    public static User Register(string email, string fullName, UserRole role,
        DateTime registeredAt, DateTime birthday = default)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty", nameof(email));
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("FullName cannot be empty", nameof(fullName));
        
        var guid = Guid.NewGuid();
        return new User(guid, email, fullName, role, registeredAt, birthday);
    }
    
    public static User Create(
        Guid id,
        string email,
        string fullName,
        UserRole role,
        DateTime registeredAt,
        DateTime? birthday)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Id cannot be empty", nameof(id));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty", nameof(email));
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("FullName cannot be empty", nameof(fullName));

        return new User(id, email, fullName, role, registeredAt, birthday);
    }

    private void SetRole(UserRole role)
    {
        throw new NotImplementedException();
    }

    public void SetEmail(string newEmail)
    {
        throw new NotImplementedException();
    }

    public void SetFullName(string newFullName)
    {
        throw new NotImplementedException();
    }
}