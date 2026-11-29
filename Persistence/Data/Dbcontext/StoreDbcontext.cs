using Domain.Module;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Dbcontext
{
    public class StoreDbcontext(DbContextOptions<StoreDbcontext> options):DbContext(options)
    {
         public DbSet<Product> Products {  get; set; }
        public DbSet<ProductName> ProductNames { get; set; }
        public DbSet<ProductType> ProductTypes {  get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }

    }
}
