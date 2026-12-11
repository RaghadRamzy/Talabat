using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.restaurants.Command.Delete
{
    public class DeleteRestaurantCommandHandler:IRequestHandler<DeleteRestaurantCommand, bool>
{
    private readonly IGenericRepository<Restaurant> _restaurantRepository;

    public DeleteRestaurantCommandHandler(
        IGenericRepository<Restaurant> restaurantRepository)
    {
        _restaurantRepository = restaurantRepository;
    }

        public async Task<bool> Handle(
         DeleteRestaurantCommand request,
         CancellationToken cancellationToken)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(request.Id);

            if (restaurant == null)
                return false;

            restaurant.IsActive = false;

            _restaurantRepository.Update(restaurant);

            await _restaurantRepository.SaveAsync();

            return true;
        }
    }
    }
