using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat.Application.Features.products.Command.Update
{
    public class UpdateProductCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? PictureUrl { get; set; }
        public bool IsAvailable { get; set; }
        public int RestaurantId { get; set; }
        public int CategoryId { get; set; }
    
    }
}
