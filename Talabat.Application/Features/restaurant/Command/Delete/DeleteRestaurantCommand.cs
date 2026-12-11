using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat.Application.Features.restaurants.Command.Delete

{
    public class DeleteRestaurantCommand : IRequest<bool>
    {
        public int Id { get; set; }

        public DeleteRestaurantCommand(int id)
        {
            Id = id;
        }
    }
}
