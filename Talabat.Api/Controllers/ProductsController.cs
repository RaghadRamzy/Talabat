using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.Application.Features.products.Command.Create;
using Talabat.Application.Features.products.Command.Update;
using Talabat.Application.Features.products.Command.Delete;
using Talabat.Application.Features.products.Query.GetAll;
using Talabat.Application.Features.products.Query.GetById;
using Talabat.Application.Features.categories.Command.Create;
using Talabat.Application.Features.categories.Command.Update;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.RateLimiting;


namespace Talabat.Api.Controllers
{
    [EnableRateLimiting("FixedPolicy")] 
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ISender _sender;
        private readonly ILogger<ProductsController> logger;

        // ISender is an interface that is implemented by the Mediator class, and it is used to send requests to the Mediator class
        public ProductsController(ILogger<ProductsController> logger, ISender sender)
        {
            this.logger = logger;
            this._sender = sender;
        }
      

        [HttpGet]
        public async Task<IActionResult> GetAllProducts(
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Getting all products");
            var products = await _sender.Send(
                new GetAllProductsQuery(),
                cancellationToken);
            logger.LogInformation("Returning all products");
            return Ok(products);
        }
        [HttpPost]
        public async Task<IActionResult> CreateProduct(
           CreateProductCommand command,
           CancellationToken cancellationToken)
        {
            var productId = await _sender.Send(command, cancellationToken);

            return StatusCode(201, new
            {
                Id = productId,
                Message = "Product created successfully"
            });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProductById(int id, CancellationToken cancellationToken)
        {
            var product = await _sender.Send(
                new GetProductByIdQuery(id),
                cancellationToken);

            if (product == null)
                return NotFound(new { Message = $"Product with ID {id} was not found." });

            return Ok(product);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct(
            int id,
            [FromBody]UpdateProductCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;

            var result = await _sender.Send(command, cancellationToken);

            if (!result)
                return NotFound(new
                {
                    Message = $"Product with ID {id} was not found."
                });

            return Ok(new
            {
                Message = "Product updated successfully"
            });
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(
              int id,
              CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new DeleteProductCommand(id),
                cancellationToken);

            if (!result)
                return NotFound(new { Message = "Product not found." });

            return Ok(new { Message = "Product marked as unavailable." });
        }
    }
}
