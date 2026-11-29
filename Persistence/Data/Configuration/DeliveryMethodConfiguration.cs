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
    public class DeliveryMethodConfiguration : IEntityTypeConfiguration<DeliveryMethod>
    {
        public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
        {
            builder.ToTable("DeliveryMethod");
            builder.Property(p => p.Price).HasColumnType("decimal(8,2)");
            builder.Property(p => p.Description).HasColumnType("nvarchar(100)");
            builder.Property(p => p.ShortName).HasColumnType("nvarchar(50)");
            builder.Property(p => p.DeliveryTime).HasColumnType("nvarchar(50)");

        }
    }
}
