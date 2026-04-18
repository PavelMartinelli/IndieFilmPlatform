using Domain.Entitie;

namespace Domain.Interface;

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    public Task<RefreshToken> GetByTokenIdAsync(string tokenId,
        CancellationToken cancellationToken = default);

    public Task RevokeAllForUserAsync(Guid userId, 
        CancellationToken cancellationToken = default);

    public Task RemoveExpiredTokensAsync(DateTime now, 
        CancellationToken cancellationToken = default);

}