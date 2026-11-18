using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SovereignStore.Application.Products.Commands;
using SovereignStore.Application.Products.Commands.DeleteProduct;
using SovereignStore.Application.Products.Commands.UpdateProduct;
using SovereignStore.Application.Products.DTOs;
using SovereignStore.Application.Products.Queries;

namespace SovereignStore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ISender _sender;

        public ProductsController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts(
            [FromQuery] GetProductsWithPaginationQuery query, 
            CancellationToken cancellationToken)

        {
            var result = await _sender.Send(query, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{productId:guid}")]
        public async Task<IActionResult> GetProductById(Guid productId, CancellationToken cancellationToken)
        {
            var query = new GetProductByIdQuery(productId);

            var product = await _sender.Send(query, cancellationToken);

            if (product != null)
            {
                return Ok(product);
            }

            return NotFound();
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductCommand command, CancellationToken cancellationToken)
        {
            var productId = await _sender.Send(command, cancellationToken);

            return Ok(productId);
        }

        [HttpPut("{productId:guid}")]
        public async Task<IActionResult> Update(Guid productId, UpdateProductRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateProductCommand(productId, request.Name, request.Price, request.Stock);
            var result = await _sender.Send(command, cancellationToken);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var command = new DeleteProductCommand(id);
            var result = await _sender.Send(command, cancellationToken);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
