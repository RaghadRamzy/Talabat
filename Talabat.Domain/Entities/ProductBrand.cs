using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat.Domain.Entities
{
    public class ProductBrand :BaseEntity
    {
      public string Name { get; set; }

      //public ICollection<Product> products { get; set; }
      //i can remove this because entity framework smart enough to under stand that this relation is one to many.
    }
}
