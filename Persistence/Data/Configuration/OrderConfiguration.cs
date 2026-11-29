using Domain.Module.OrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Configuration
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");
            builder.Property(p => p.SubTotal).HasColumnType("decimal(8,2)");
            builder.HasMany(p => p.Items).WithOne().OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(p => p.DeliveryMethod).WithMany().HasForeignKey(p=>p.DeliveryMethodId);
            builder.OwnsOne(p => p.Address);
        }
    }
}
