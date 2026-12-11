using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.DTOs;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.restaurants.Query.GetById
{
    public class GetRestaurantByIdQueryHandler
      : IRequestHandler<GetRestaurantByIdQuery, RestaurantDto?>
    {
        private readonly IGenericRepository<Restaurant> _restaurantRepository;

        public GetRestaurantByIdQueryHandler(
            IGenericRepository<Restaurant> restaurantRepository)
        {
            _restaurantRepository = restaurantRepository;
        }


        public async Task<RestaurantDto?> Handle(
    GetRestaurantByIdQuery request,
    CancellationToken cancellationToken)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(request.Id);

            if (restaurant == null || !restaurant.IsActive)
                return null;

            return new RestaurantDto
            {
                Id = restaurant.Id,
                Name = restaurant.Name,
                Description = restaurant.Description,
                PhoneNumber = restaurant.PhoneNumber,
                Address = restaurant.Address,
                IsActive = restaurant.IsActive
            };
        }
    }
    
}
