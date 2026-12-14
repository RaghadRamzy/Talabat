using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.Features.orders.Command.Create;
using Talabat.Application.Interfaces;
using Talabat.Core.Entities;
using Talabat.Core.Enum;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.orders.Command.Create
{
    public class CreateOrderCommandHandler
    : IRequestHandler<CreateOrderCommand, int>
    {
        private readonly ICartRepository _cartRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IGenericRepository<Customer> _customerRepository;

        public CreateOrderCommandHandler(
            ICartRepository cartRepository,
            IOrderRepository orderRepository,
            IGenericRepository<Customer> customerRepository)
        {
            _cartRepository = cartRepository;
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
        }

        public async Task<int> Handle(
            CreateOrderCommand request,
            CancellationToken cancellationToken)
        {
            // Check customer
            var customer = await _customerRepository
                .GetByIdAsync(request.CustomerId);

            if (customer == null)
                throw new Exception("Customer not found.");

            // Get customer's cart
            var cart = await _cartRepository
                .GetCartByCustomerIdAsync(request.CustomerId);

            if (cart == null || !cart.CartItems.Any())
                throw new Exception("Cart is empty.");

            // Ensure all products belong to the same restaurant
            var restaurantIds = cart.CartItems
                .Select(x => x.Product.RestaurantId)
                .Distinct()
                .ToList();

            if (restaurantIds.Count != 1)
                throw new Exception(
                    "An order must contain products from one restaurant.");

            if (cart.CartItems.Any(x => !x.Product.IsAvailable))
                throw new Exception(
                    "One or more products are unavailable.");

            // Calculate subtotal
            decimal subTotal = cart.CartItems.Sum(
                x => x.Product.Price * x.Quantity);

            decimal deliveryFee = 30;

            // Create order
            var order = new Order
            {
                CustomerId = request.CustomerId,
                AddressId = request.AddressId,
                RestaurantId = restaurantIds[0],

                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,

                subtotal = subTotal,
                deliveryFee = deliveryFee,
                total = subTotal + deliveryFee,

                OrderItems = cart.CartItems.Select(item => new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price
                }).ToList()
            };

            await _orderRepository.AddAsync(order);

            // Clear cart
            cart.CartItems.Clear();

            await _cartRepository.SaveChangesAsync();

            return order.Id;
        }
    }
}
