using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.Features.carts.Command.Clear;
using Talabat.Application.Interfaces;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.carts.Command.Clear
{
    public class ClearCartCommandHandler
     : IRequestHandler<ClearCartCommand, bool>
    {
        private readonly ICartRepository _cartRepository;

        public ClearCartCommandHandler(
            ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task<bool> Handle(
            ClearCartCommand request,
            CancellationToken cancellationToken)
        {
            var cart = await _cartRepository
                .GetCartByCustomerIdAsync(request.CustomerId);

            if (cart == null)
                return false;

            cart.CartItems.Clear();

            await _cartRepository.SaveChangesAsync();

            return true;
        }
    }
}
