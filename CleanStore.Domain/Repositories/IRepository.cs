using CleanStore.Domain.Abstractions;

namespace CleanStore.Domain.Repositories
{
    public interface IRepository<T> where T : IAggregateRoot;
}
