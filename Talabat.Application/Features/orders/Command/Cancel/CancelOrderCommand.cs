using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat.Application.Features.orders.Command.Cancel

{
    public class CancelOrderCommand : IRequest<bool>
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
    }
}
