using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.Features.orders.Command.Update;
using Talabat.Application.Interfaces;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.orders.Command.Update
{

    public class UpdateOrderStatusCommandHandler
        : IRequestHandler<UpdateOrderStatusCommand, bool>
    {
        private readonly IOrderRepository _orderRepository;

        public UpdateOrderStatusCommandHandler(
            IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<bool> Handle(
            UpdateOrderStatusCommand request,
            CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(
                request.OrderId);

            if (order == null)
                return false;

            order.Status = request.Status;

            await _orderRepository.SaveChangesAsync();

            return true;
        }
    }
}
