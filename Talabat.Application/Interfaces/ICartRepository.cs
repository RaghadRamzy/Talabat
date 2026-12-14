using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Entities;

namespace Talabat.Application.Interfaces
{
    public interface ICartRepository
    {
        Task<Cart?> GetCartByCustomerIdAsync(int customerId);

        Task<Product?> GetProductByIdAsync(int productId);

        Task AddCartAsync(Cart cart);

        Task SaveChangesAsync();
    }
}
