namespace Domain.Interface;

public interface IRepository<T> where T : class
{
    public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    public Task AddAsync(T entity , CancellationToken cancellationToken = default);
    public Task UpdateAsync(T entity);
    public Task DeleteAsync(T entity);
}