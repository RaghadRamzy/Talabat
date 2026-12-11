using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.DTOs;

namespace Talabat.Application.Features.carts.Query.GetAll
{
    public class GetCartQuery : IRequest<CartDto?>
    {
        public int CustomerId { get; set; }

        public GetCartQuery(int customerId)
        {
            CustomerId = customerId;
        }
    }
}
