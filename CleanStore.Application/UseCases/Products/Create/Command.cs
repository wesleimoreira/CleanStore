using CleanStore.Domain.Abstractions;
using MediatR;

namespace CleanStore.Application.UseCases.Products.Create
{
    public sealed record Command(string Title) : IRequest<Result<Response>>;
}
