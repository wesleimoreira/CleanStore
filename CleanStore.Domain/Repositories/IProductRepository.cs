using CleanStore.Domain.Abstractions;
using CleanStore.Domain.Entities;

namespace CleanStore.Domain.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<Product?> GetByIdAsync(Specification<Product> specification, CancellationToken cancellationToken = default);

        Task CreateAsync(Product product, CancellationToken cancellationToken);
    }
}
