using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.DTOs;

namespace Talabat.Application.Features.restaurants.Query.GetById
{
    public class GetRestaurantByIdQuery :IRequest<RestaurantDto>
    {
        public int Id { get; set; }

        public GetRestaurantByIdQuery(int id)
        {
            Id = id;
        }
    }
}
