using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.Application.Features.restaurants.Command.Create;
using Talabat.Application.Features.restaurants.Command.Delete;
using Talabat.Application.Features.restaurants.Command.Update;
using Talabat.Application.Features.restaurants.Query.GetAll;
using Talabat.Application.Features.restaurants.Query.GetById;

namespace Talabat.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantsController : ControllerBase
    {
        private readonly ISender _sender;

        public RestaurantsController(ISender sender)
        {
            _sender = sender;
        }

        // GET: api/Restaurants
        [HttpGet]
        public async Task<IActionResult> GetAllRestaurants(
            CancellationToken cancellationToken)
        {
            var restaurants = await _sender.Send(
                new GetAllRestaurantQuery(),
                cancellationToken);

            return Ok(restaurants);
        }

        // GET: api/Restaurants/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetRestaurantById(
            int id,
            CancellationToken cancellationToken)
        {
            var restaurant = await _sender.Send(
                new GetRestaurantByIdQuery(id),
                cancellationToken);

            if (restaurant == null)
                return NotFound(new { Message = "Restaurant not found." });

            return Ok(restaurant);
        }

        // POST: api/Restaurants
        [HttpPost]
        public async Task<IActionResult> CreateRestaurant(
            CreateRestaurantCommand command,
            CancellationToken cancellationToken)
        {
            var restaurantId = await _sender.Send(command, cancellationToken);

            return StatusCode(201, new
            {
                Id = restaurantId,
                Message = "Restaurant created successfully."
            });
        }

        // PUT: api/Restaurants/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRestaurant(
            int id,
            UpdateRestaurantCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;

            var result = await _sender.Send(command, cancellationToken);

            if (!result)
                return NotFound(new { Message = "Restaurant not found." });

            return Ok(new { Message = "Restaurant updated successfully." });
        }

        // DELETE: api/Restaurants/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRestaurant(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new DeleteRestaurantCommand(id),
                cancellationToken);

            if (!result)
                return NotFound(new { Message = "Restaurant not found." });

            return Ok(new { Message = "Restaurant deactivated successfully." });
        }
    }
}
