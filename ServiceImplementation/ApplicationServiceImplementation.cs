//using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using ServiceAbstraction.Services;
using ServiceImplementation.MappingProfile;
using ServiceImplementation.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ServiceImplementation
{
    public static class ApplicationServiceImplementation
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection Services) 
        {
            Services.AddAutoMapper(d => d.AddProfile(new ProductProfile()));
            Services.AddAutoMapper(d => d.AddProfile(new BasketProfile()));
            Services.AddAutoMapper(d => d.AddProfile(new IdentityProfile()));
            Services.AddAutoMapper(d => d.AddProfile(new OrderProfile()));





            Services.AddScoped<IServicesManager, ServiceManagerRefactorWithDelegete>();
            Services.AddScoped<IProductServices, ProductServices>();
            Services.AddScoped<ICacheService, CacheService>();
            Services.AddScoped<Func<IProductServices>>(p => () => p.GetRequiredService<IProductServices>());

            Services.AddScoped<IBasketService, BasketService>();
            Services.AddScoped<Func<IBasketService>>(p => () => p.GetRequiredService<IBasketService>());

            Services.AddScoped<IAuthenticationService,AuthenticationService>();
            Services.AddScoped<Func<IAuthenticationService>>(p => () => p.GetRequiredService<IAuthenticationService>()); 
            
            Services.AddScoped<IOrderService, OrderService>();
            Services.AddScoped<Func<IOrderService>>(p => () => p.GetRequiredService<IOrderService>());

            Services.AddScoped<IPaymentService, PaymentService>();
            Services.AddScoped<Func<IPaymentService>>(p => () => p.GetRequiredService<IPaymentService>());

            return Services;
        }
    }
}
