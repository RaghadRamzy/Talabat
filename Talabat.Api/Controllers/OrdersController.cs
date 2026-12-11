using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.Application.Features.orders.Command.Cancel;
using Talabat.Application.Features.orders.Command.Create;
using Talabat.Application.Features.orders.Command.Update;
using Talabat.Application.Features.orders.Query.GetAll;
using Talabat.Application.Features.products.Query.GetById;

namespace Talabat.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // POST: api/Orders
        [HttpPost]
        public async Task<IActionResult> CreateOrder(
            [FromBody] CreateOrderCommand command)
        {
            var orderId = await _mediator.Send(command);

            return Ok(new
            {
                Message = "Order created successfully.",
                OrderId = orderId
            });
        }

        // GET: api/Orders/customer/1
        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetCustomerOrders(int customerId)
        {
            var result = await _mediator.Send(
                new GetAllCustomerOrdersQuery(customerId));

            return Ok(result);
        }

        // GET: api/Orders/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var result = await _mediator.Send(
                new GetOrderByIdQuery(id));

            if (result == null)
                return NotFound("Order not found.");

            return Ok(result);
        }

        // PUT: api/Orders/1/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(
            int id,
            [FromBody] UpdateOrderStatusCommand command)
        {
            command.OrderId = id;

            var result = await _mediator.Send(command);

            if (!result)
                return NotFound("Order not found.");

            return Ok("Order status updated successfully.");
        }

        // PUT: api/Orders/1/cancel
        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> CancelOrder(
            int id,
            [FromBody] CancelOrderCommand command)
        {
            command.OrderId = id;

            var result = await _mediator.Send(command);

            if (!result)
                return BadRequest("Unable to cancel this order.");

            return Ok("Order cancelled successfully.");
        }
    }
}
