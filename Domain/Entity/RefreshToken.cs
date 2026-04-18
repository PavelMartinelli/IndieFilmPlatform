using Domain.Abstractions;

namespace Domain.Entitie;

public class RefreshToken: Entity<Guid>
{
    public RefreshToken(Guid id) : base(id)
    { }

    public RefreshToken() : base(Guid.NewGuid())
    { }

    public string TokenId { get; set; }
    public Guid UserId { get; set; }
    public DateTime ExpiryDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? ReplacedByTokenId { get; set; }
}