using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.Interfaces;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.carts.Command.Update
{

    public class UpdateCartItemQuantityCommandHandler
     : IRequestHandler<UpdateCartItemQuantityCommand, bool>
    {
        private readonly ICartRepository _cartRepository;

        public UpdateCartItemQuantityCommandHandler(
            ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task<bool> Handle(
            UpdateCartItemQuantityCommand request,
            CancellationToken cancellationToken)
        {
            if (request.Quantity <= 0)
                return false;

            var cart = await _cartRepository
                .GetCartByCustomerIdAsync(request.CustomerId);

            if (cart == null)
                return false;

            var cartItem = cart.CartItems
                .FirstOrDefault(x => x.ProductId == request.ProductId);

            if (cartItem == null)
                return false;

            cartItem.Quantity = request.Quantity;

            await _cartRepository.SaveChangesAsync();

            return true;
        }
    }
}