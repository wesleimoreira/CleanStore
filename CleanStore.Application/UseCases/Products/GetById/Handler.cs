using CleanStore.Domain.Abstractions;
using CleanStore.Domain.Repositories;
using CleanStore.Domain.Specifications.Products;
using MediatR;

namespace CleanStore.Application.UseCases.Products.GetById
{
    public sealed class Handler(IProductRepository repository) : IRequestHandler<Command, Result<Response>>
    {
        public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
        {
            var spec = new GetProductByIdSpecification(request.Id);

            var product = await repository.GetByIdAsync(spec, cancellationToken);

            if (product is null)
            {
                return Result.Failure<Response>(new Error("404", "Product not found"));
            }

            return Result.Success<Response>(new Response(product.Id, product.Title));
        }
    }
}
