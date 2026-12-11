using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Enum;

namespace Talabat.Application.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int RestaurantId { get; set; }

        public DateTime OrderDate { get; set; }

        public OrderStatus Status { get; set; }

        public decimal SubTotal { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal Total { get; set; }

        public List<OrderItemDto> Items { get; set; } = new();
    }
}
