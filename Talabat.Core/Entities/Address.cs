using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Talabat.Core.Entities
{
    public class Address: BaseEntity
    {
        [ForeignKey("Customer")]
        public int CustomerId { get; set; }
        public string street { get; set; }
        public string city { get; set; }
        public string buildingNumber { get; set; }
        public string apartmentNumber { get; set; }
        public bool isDefault { get; set; }
        public Customer customer { get; set; }

    }
}
