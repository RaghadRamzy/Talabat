using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Talabat.Core.Enum;

namespace Talabat.Core.Entities
{
    public class Order : BaseEntity
    {
        public int CustomerId { get; set; }
        public int RestaurantId { get; set; }
        public int AddressId { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public decimal subtotal { get; set; }
        public decimal deliveryFee { get; set; }
        public decimal total { get; set; }
        public Restaurant Restaurant { get; set; }
        public Address Address { get; set; }
        public Customer Customer { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }




    }
}
