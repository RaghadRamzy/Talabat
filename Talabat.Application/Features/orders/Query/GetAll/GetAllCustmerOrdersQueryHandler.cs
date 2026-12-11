using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Talabat.Application.DTOs;
using Talabat.Application.Interfaces;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.orders.Query.GetAll
{
    public class GetAllCustomerOrdersQueryHandler
       : IRequestHandler<GetAllCustomerOrdersQuery, List<OrderDto>>
    {
        private readonly IOrderRepository _orderRepository;

        public GetAllCustomerOrdersQueryHandler(
            IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<List<OrderDto>> Handle(
            GetAllCustomerOrdersQuery request,
            CancellationToken cancellationToken)
        {
            var orders = await _orderRepository
                .GetCustomerOrdersAsync(request.CustomerId);

            return orders.Select(order => new OrderDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                RestaurantId = order.RestaurantId,
                OrderDate = order.OrderDate,
                Status = order.Status,
                SubTotal = order.subtotal,
                DeliveryFee = order.deliveryFee,
                Total = order.total,

                Items = order.OrderItems.Select(item => new OrderItemDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()

            }).ToList();
        }
    }
}
