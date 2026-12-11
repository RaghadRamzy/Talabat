using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Entities;

namespace Talabat.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(int id);

        Task<IReadOnlyList<Order>> GetCustomerOrdersAsync(int customerId);

        Task AddAsync(Order order);

        Task SaveChangesAsync();
    }
}
