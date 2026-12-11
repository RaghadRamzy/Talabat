using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat.Application.DTOs
{
    public class CartDto
    {
        public int CartId { get; set; }
        public int CustomerId { get; set; }
        public List<CartItemDto> Items { get; set; } = new();
        public decimal Total => Items.Sum(x => x.SubTotal);
    }
}
