using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.DTOs;

namespace Talabat.Application.Features.restaurants.Query.GetAll
{
    public class GetAllRestaurantQuery : IRequest<List<RestaurantDto>>
    {
    }
}
