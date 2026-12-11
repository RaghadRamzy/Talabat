using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.Features.carts.Command.Create;
using Talabat.Application.Interfaces;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.carts.Command.Create
{
    public class AddProductToCartCommandHandler
     : IRequestHandler<AddProductToCartCommand, bool>
    {
        private readonly ICartRepository _cartRepository;
        private readonly IGenericRepository<Customer> _customerRepository;

        public AddProductToCartCommandHandler(
            ICartRepository cartRepository,
            IGenericRepository<Customer> customerRepository)
        {
            _cartRepository = cartRepository;
            _customerRepository = customerRepository;
        }

        public async Task<bool> Handle(
            AddProductToCartCommand request,
            CancellationToken cancellationToken)
        {
            if (request.Quantity <= 0)
                return false;

            var customer = await _customerRepository
                .GetByIdAsync(request.CustomerId);

            if (customer == null)
                return false;

            var product = await _cartRepository
                .GetProductByIdAsync(request.ProductId);

            if (product == null || !product.IsAvailable)
                return false;

            var cart = await _cartRepository
                .GetCartByCustomerIdAsync(request.CustomerId);

            if (cart == null)
            {
                cart = new Cart
                {
                    CustomerId = request.CustomerId,
                    CartItems = new List<CartItem>()
                };

                await _cartRepository.AddCartAsync(cart);
            }

            var existingItem = cart.CartItems
                .FirstOrDefault(x => x.ProductId == request.ProductId);

            if (existingItem != null)
            {
                existingItem.Quantity += request.Quantity;
            }
            else
            {
                cart.CartItems.Add(new CartItem
                {
                    ProductId = request.ProductId,
                    Quantity = request.Quantity
                });
            }

            await _cartRepository.SaveChangesAsync();

            return true;
        }
    }
}
