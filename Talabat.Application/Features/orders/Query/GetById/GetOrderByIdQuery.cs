using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.DTOs;

namespace Talabat.Application.Features.products.Query.GetById
{
    public class GetOrderByIdQuery : IRequest<OrderDto?>
    {
        public int Id { get; set; }

        public GetOrderByIdQuery(int id)
        {
            Id = id;
        }
    
}
}
