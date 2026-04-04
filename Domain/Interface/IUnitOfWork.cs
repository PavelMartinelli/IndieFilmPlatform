namespace Domain.Interface;

public interface IUnitOfWork
{
    Task SaveChangesAsync();
}