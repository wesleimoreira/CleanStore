using CleanStore.Domain.Abstractions;
using CleanStore.Domain.Entities;
using CleanStore.Domain.Repositories;
using CleanStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanStore.Infrastructure.Repositories
{
    public class ProductRepository(AppDbContext context) : IProductRepository
    {
        public async Task<Product?> GetByIdAsync(Specification<Product> specification, CancellationToken cancellationToken = default)
        {
            return await context.Products.Where(specification.ToExpression()).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task CreateAsync(Product product, CancellationToken cancellationToken)
        {
            await context.Products.AddAsync(product, cancellationToken);
        }
    }
}
