using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string PictureUrl { get; set; }
        public ProductType ProductType { get; set; }
        public int ProductTypeId { get; set; } // and this too

        public ProductBrand ProductBrand { get; set; }
        public int ProductBrandId { get; set; } // it can understand that this is the foreign key
      
    }
}
