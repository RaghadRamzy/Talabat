using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat.Application.Features.orders.Command.Create
{
    public class CreateOrderCommand: IRequest<int>
    {
        public int CustomerId { get; set; }
        public int AddressId { get; set; }
    }
}
