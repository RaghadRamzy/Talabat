using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.Application.Features.carts.Command.Clear;
using Talabat.Application.Features.carts.Command.Create;
using Talabat.Application.Features.carts.Command.Delete;
using Talabat.Application.Features.carts.Command.Update;
using Talabat.Application.Features.carts.Query.GetAll;

namespace Talabat.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CartsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{customerId}")]
        public async Task<IActionResult> GetCart(int customerId)
        {
            var result = await _mediator.Send(
                new GetCartQuery(customerId));

            if (result == null)
                return NotFound("Cart not found.");

            return Ok(result);
        }

        [HttpPost("{customerId}/items")]
        public async Task<IActionResult> AddProduct(
            int customerId,
            [FromBody] AddProductToCartCommand command)
        {
            command.CustomerId = customerId;

            var result = await _mediator.Send(command);

            if (!result)
                return BadRequest("Unable to add product to cart.");

            return Ok("Product added to cart successfully.");
        }

        [HttpPut("{customerId}/items/{productId}")]
        public async Task<IActionResult> UpdateQuantity(
            int customerId,
            int productId,
            [FromBody] UpdateCartItemQuantityCommand command)
        {
            command.CustomerId = customerId;
            command.ProductId = productId;

            var result = await _mediator.Send(command);

            if (!result)
                return BadRequest("Unable to update cart item.");

            return Ok("Cart item updated successfully.");
        }

        [HttpDelete("{customerId}/items/{productId}")]
        public async Task<IActionResult> RemoveProduct(
            int customerId,
            int productId)
        {
            var result = await _mediator.Send(
                new RemoveCartItemCommand
                {
                    CustomerId = customerId,
                    ProductId = productId
                });

            if (!result)
                return NotFound("Cart item not found.");

            return Ok("Product removed from cart.");
        }

        [HttpDelete("{customerId}/clear")]
        public async Task<IActionResult> ClearCart(int customerId)
        {
            var result = await _mediator.Send(
                new ClearCartCommand(customerId));

            if (!result)
                return NotFound("Cart not found.");

            return Ok("Cart cleared successfully.");
        }
    }
}

