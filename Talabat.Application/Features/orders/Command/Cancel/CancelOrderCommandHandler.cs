using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.Features.orders.Command.Cancel;
using Talabat.Application.Interfaces;
using Talabat.Core.Entities;
using Talabat.Core.Enum;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.orders.Command.Cancel
{
    public class CancelOrderCommandHandler
     : IRequestHandler<CancelOrderCommand, bool>
    {
        private readonly IOrderRepository _orderRepository;

        public CancelOrderCommandHandler(
            IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<bool> Handle(
            CancelOrderCommand request,
            CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(
                request.OrderId);

            if (order == null)
                return false;

            if (order.CustomerId != request.CustomerId)
                return false;

            if (order.Status != OrderStatus.Pending)
                return false;

            order.Status = OrderStatus.Cancelled;

            await _orderRepository.SaveChangesAsync();

            return true;
        }
    }
}
