using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Entities;

namespace Talabat.Infrastructure.Data.Configurations
{
    public class AddressConfiguration : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.street)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.city)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.buildingNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(a => a.apartmentNumber)
                .HasMaxLength(20);

            builder.Property(a => a.isDefault)
                .IsRequired();
        }
    }
}
