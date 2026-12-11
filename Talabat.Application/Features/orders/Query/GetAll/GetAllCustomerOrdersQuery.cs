using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.DTOs;

namespace Talabat.Application.Features.orders.Query.GetAll
{
    public class GetAllCustomerOrdersQuery : IRequest<List<OrderDto>>
    {
        public int CustomerId { get; set; }

        public GetAllCustomerOrdersQuery(int customerId)
        {
            CustomerId = customerId;
        }
    }
}
