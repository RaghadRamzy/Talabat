using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Talabat.Core.Entities
{
    public class Restaurant : BaseEntity
    {
      
        public string Name { get; set; }
        public string Description { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Product> Products { get; set; } = new Collection<Product>();
        public ICollection<Order> Orders { get; set; } = new Collection<Order>();
    }
}
