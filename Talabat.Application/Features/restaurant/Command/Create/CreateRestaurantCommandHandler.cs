using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.restaurants.Command.Create
{
    public class CreateRestaurantCommandHandler: IRequestHandler<CreateRestaurantCommand, int>
{
    private readonly IGenericRepository<Restaurant> _restaurantRepository;

        public CreateRestaurantCommandHandler(
            IGenericRepository<Restaurant> restaurantRepository)
        {
            _restaurantRepository = restaurantRepository;
        }

        public async Task<int> Handle(
           CreateRestaurantCommand request,
           CancellationToken cancellationToken)
        {
            var restaurant = new Restaurant
            {
                Name = request.Name,
                Description = request.Description,
                PhoneNumber = request.PhoneNumber,
                Address = request.Address,
                IsActive = true
            };

            await _restaurantRepository.AddAsync(restaurant);
            await _restaurantRepository.SaveAsync();

            return restaurant.Id;
        }
    }
    }
