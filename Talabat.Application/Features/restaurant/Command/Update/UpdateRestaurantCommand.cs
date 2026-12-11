using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat.Application.Features.restaurants.Command.Update
{
    public class UpdateRestaurantCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

    }
}
