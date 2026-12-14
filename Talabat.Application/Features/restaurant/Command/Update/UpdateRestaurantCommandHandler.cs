using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.restaurants.Command.Update
{
    public class UpdateRestaurantCommandHandler
       : IRequestHandler<UpdateRestaurantCommand, bool>
    {
        private readonly IGenericRepository<Restaurant> _restaurantRepository;

        public UpdateRestaurantCommandHandler(
            IGenericRepository<Restaurant> restaurantRepository)
        {
            _restaurantRepository = restaurantRepository;
        }

        public async Task<bool> Handle(
       UpdateRestaurantCommand request,
       CancellationToken cancellationToken)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(request.Id);

            if (restaurant == null)
                return false;

            restaurant.Name = request.Name;
            restaurant.Description = request.Description;
            restaurant.PhoneNumber = request.PhoneNumber;
            restaurant.Address = request.Address;

            _restaurantRepository.Update(restaurant);

            await _restaurantRepository.SaveAsync();

            return true;
        }
    }
}
