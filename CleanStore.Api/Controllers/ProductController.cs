using CleanStore.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CleanStore.Api.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetById([FromServices] ISender sender, Guid id, CancellationToken cancellationToken = default)
        {
            var command = new Application.UseCases.Products.GetById.Command(id);

            var result = await sender.Send(command, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromServices] ISender sender, CleanStore.Application.UseCases.Products.Create.Command command, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(command, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }
    }
}
