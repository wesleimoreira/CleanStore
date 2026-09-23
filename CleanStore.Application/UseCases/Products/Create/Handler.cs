using CleanStore.Domain.Abstractions;
using CleanStore.Domain.Entities;
using CleanStore.Domain.Repositories;
using MediatR;

namespace CleanStore.Application.UseCases.Products.Create
{
    public sealed class Handler(IProductRepository repository, IUnitOfWork unitOfWork) : IRequestHandler<Command, Result<Response>>
    {
        public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
        {
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Title = request.Title
            };

            await repository.CreateAsync(product, cancellationToken);
            await unitOfWork.CommitAsync();

            return Result.Success(new Response("Produto criado com sucesso!"));
        }
    }
}
