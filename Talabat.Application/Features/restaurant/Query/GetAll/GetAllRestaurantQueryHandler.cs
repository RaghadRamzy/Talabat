using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Talabat.Application.DTOs;
using Talabat.Application.Features.restaurants.Query.GetAll;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.restaurants.Query.GetAll
{
    public class GetAllRestaurantQueryHandler
     : IRequestHandler<GetAllRestaurantQuery, List<RestaurantDto>>
    {
        private readonly IGenericRepository<Restaurant> _restaurantRepository; 
        public GetAllRestaurantQueryHandler(
            IGenericRepository<Restaurant> restaurantRepository)
        {
            _restaurantRepository = restaurantRepository;
        }

        public async Task<List<RestaurantDto>> Handle(
         GetAllRestaurantQuery request,
         CancellationToken cancellationToken)
        {
            var restaurants = await _restaurantRepository.GetAllAsync();

            return restaurants
                .Where(r => r.IsActive)
                .Select(r => new RestaurantDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Description = r.Description,
                    PhoneNumber = r.PhoneNumber,
                    Address = r.Address,
                    IsActive = r.IsActive
                })
                .ToList();
        }

    }
}
