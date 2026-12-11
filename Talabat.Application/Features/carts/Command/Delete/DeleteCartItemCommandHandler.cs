using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.Features.carts.Command.Delete;
using Talabat.Application.Interfaces;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.carts.Command.Delete
{
    public class RemoveCartItemCommandHandler
    : IRequestHandler<RemoveCartItemCommand, bool>
    {
        private readonly ICartRepository _cartRepository;

        public RemoveCartItemCommandHandler(
            ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task<bool> Handle(
            RemoveCartItemCommand request,
            CancellationToken cancellationToken)
        {
            var cart = await _cartRepository
                .GetCartByCustomerIdAsync(request.CustomerId);

            if (cart == null)
                return false;

            var cartItem = cart.CartItems
                .FirstOrDefault(x => x.ProductId == request.ProductId);

            if (cartItem == null)
                return false;

            cart.CartItems.Remove(cartItem);

            await _cartRepository.SaveChangesAsync();

            return true;
        }
    }
}
