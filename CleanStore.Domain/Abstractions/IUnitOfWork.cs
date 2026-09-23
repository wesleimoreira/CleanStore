namespace CleanStore.Domain.Abstractions
{
    public interface IUnitOfWork
    {
        Task CommitAsync();
    }
}
