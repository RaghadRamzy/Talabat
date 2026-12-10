using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat.Core.Entities
{
    public class Customer :BaseEntity
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public ICollection<Address> Addresses { get; set; }
        public Cart Cart { get; set; }
        public ICollection<Order> Orders { get; set; }

    }
}
