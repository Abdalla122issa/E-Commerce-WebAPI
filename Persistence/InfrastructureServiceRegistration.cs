using Domain.Contract;
using Domain.Module.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Data.Dbcontext;
using Persistence.ImplementInterface;
using Persistence.ImplementInterface.Repositiory;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection Services,IConfiguration Configuration) 
        {
            Services.AddScoped<IDataSeeding, DataSeeding>();
            Services.AddScoped<IUnitOfWork, UnitOfWork>();
            Services.AddScoped<ICacheRepositiory, CacheRepositiory>();
            
            Services.AddDbContext<StoreDbcontext>(option =>
            {
                var connection = Configuration.GetConnectionString("Default");
                option.UseSqlServer(connection);
            });
            Services.AddDbContext<StoreIdentityDbcontext>(option =>
            {
                var connection = Configuration.GetConnectionString("IdentityConnection");

                option.UseSqlServer(connection);
            });
            Services.AddScoped<IBasketRepositiory, BasketRepositiory>();
            Services.AddSingleton<IConnectionMultiplexer>((_) =>
            {
               return ConnectionMultiplexer.Connect(Configuration.GetConnectionString("RedisConnection"));
            });
            Services.AddIdentityCore<ApplicationUser>().AddRoles<IdentityRole>().AddEntityFrameworkStores<StoreIdentityDbcontext>();
            
            return Services;
        }
    }
}
