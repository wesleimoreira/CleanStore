using CleanStore.Domain.Abstractions;
using MediatR;

namespace CleanStore.Application.UseCases.Products.GetById
{
    public sealed record Command(Guid Id) : IRequest<Result<Response>>;
}
