using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat.Application.Features.carts.Command.Delete

{
public class RemoveCartItemCommand : IRequest<bool>
    {
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
    }
}
