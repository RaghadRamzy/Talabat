using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Talabat.Core.Entities
{
    public class Product : BaseEntity
    {
       
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string PictureUrl { get; set; }
        public bool IsAvailable { get; set; }
        [ForeignKey("Restaurant")]
        public int RestaurantId { get; set; }
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public Restaurant Restaurant { get; set; }
        public Category Category { get; set; }

    }
}
