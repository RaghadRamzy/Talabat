using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat.Application.Features.carts.Command.Clear
{
    public class ClearCartCommand : IRequest<bool>
    {
        public int CustomerId { get; set; }

        public ClearCartCommand(int customerId)
        {
            CustomerId = customerId;
        }
    }
}
