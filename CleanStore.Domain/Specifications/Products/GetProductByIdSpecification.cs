using CleanStore.Domain.Abstractions;
using CleanStore.Domain.Entities;
using System.Linq.Expressions;

namespace CleanStore.Domain.Specifications.Products
{
    public class GetProductByIdSpecification(Guid id) : Specification<Product>
    {
        public override Expression<Func<Product, bool>> ToExpression()
        {
            return product => product.Id == id;
        }
    }
}
