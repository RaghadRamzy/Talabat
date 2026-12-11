using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Talabat.Application.DTOs;
using Microsoft.EntityFrameworkCore;
using Talabat.Core.Entities;
using Talabat.Application.Interfaces;

namespace Talabat.Application.Features.carts.Query.GetAll
{
    public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartDto?>
    {
        private readonly ICartRepository _cartRepository;

        public GetCartQueryHandler(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }
        public async Task<CartDto?> Handle(
        GetCartQuery request,
        CancellationToken cancellationToken)
        {
            var cart = await _cartRepository
                .GetCartByCustomerIdAsync(request.CustomerId);

            if (cart == null)
                return null;

            return new CartDto
            {
                CartId = cart.Id,
                CustomerId = cart.CustomerId,

                Items = cart.CartItems.Select(item => new CartItemDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    PictureUrl = item.Product.PictureUrl,
                    Price = item.Product.Price,
                    Quantity = item.Quantity
                }).ToList()
            };
        }

    }
}
