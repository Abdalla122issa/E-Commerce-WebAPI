using Domain.Contract;
using Domain.Module;
using Domain.Module.IdentityModule;
using Domain.Module.OrderModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.Dbcontext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistence.ImplementInterface
{
    public class DataSeeding(StoreDbcontext _dbcontext,UserManager<ApplicationUser> userManager,RoleManager<IdentityRole> roleManager, StoreIdentityDbcontext identityDbcontext) : IDataSeeding
    {
        public void DataSeed()
        {
            try
            {
                // check if no migration in table =>make migration
                if (_dbcontext.Database.GetPendingMigrations().Any())
                {
                    _dbcontext.Database.Migrate();
                }
                // put data in table
                if (!_dbcontext.ProductNames.Any())
                {
                    var productbrand = File.ReadAllText("..\\Persistence\\Data\\DataSeed\\brands.json");
                    var obj = JsonSerializer.Deserialize<List<ProductName>>(productbrand);
                    if (obj != null && obj.Any())
                    {

                        _dbcontext.ProductNames.AddRange(obj);
                    }
                }
                if (!_dbcontext.Set<DeliveryMethod>().Any())
                {
                    var deliverymethoddata = File.ReadAllText("..\\Persistence\\Data\\DataSeed\\delivery.json");
                    var obj = JsonSerializer.Deserialize<List<DeliveryMethod>>(deliverymethoddata);
                    if (obj != null && obj.Any())
                    {

                        _dbcontext.Set<DeliveryMethod>().AddRange(obj);
                    }
                }
                if (!_dbcontext.ProductTypes.Any())
                {
                    var producttype = File.ReadAllText("..\\Persistence\\Data\\DataSeed\\types.json");
                    var obj = JsonSerializer.Deserialize<List<ProductType>>(producttype);
                    if (obj != null && obj.Any())
                    {
                        _dbcontext.ProductTypes.AddRange(obj);
                    }
                }
                if (!_dbcontext.Products.Any())
                {
                    var product = File.ReadAllText("..\\Persistence\\Data\\DataSeed\\products.json");
                    var obj = JsonSerializer.Deserialize<List<Product>>(product);
                    if (obj != null && obj.Any())
                    {
                        _dbcontext.Products.AddRange(obj);
                    }
                }
                _dbcontext.SaveChanges();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async void IdentityDataSeed()
        {
            // check the  data rola
            if (!roleManager.Roles.Any())
            {
               await roleManager.CreateAsync(new IdentityRole("Admain"));
                await roleManager.CreateAsync(new IdentityRole("SuperAdmain"));
            }
            //check the data user
            try
            {
                if (!userManager.Users.Any())
                {
                    var user1 = new ApplicationUser()
                    {
                        DisplayName = "Abdalla Mohamed",
                        Email = "Abdalla@gmail.com",
                        PhoneNumber = "123456789",
                        UserName = "AbdallaMohamed"
                    };
                    var user2 = new ApplicationUser()
                    {
                        DisplayName = "Rovan Mahmoud",
                        Email = "Rovan@gmail.com",
                        PhoneNumber = "987654321",
                        UserName = "RovanMahmoud"
                    };

                    await userManager.CreateAsync(user1, "P@ssw0rd");
                    await userManager.CreateAsync(user2, "P@ssw0rd");
                    await userManager.AddToRoleAsync(user1, "SuperAdmain");
                    await userManager.AddToRoleAsync(user2, "Admain");
                    await identityDbcontext.SaveChangesAsync();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

       
    }
}
