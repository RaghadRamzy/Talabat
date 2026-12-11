using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Enum;

namespace Talabat.Application.Features.orders.Command.Update
{
    public class UpdateOrderStatusCommand : IRequest<bool>
    {
        public int OrderId { get; set; }
        public OrderStatus Status { get; set; }

    }
}
