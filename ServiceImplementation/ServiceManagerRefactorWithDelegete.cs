using ServiceAbstraction.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation
{
    public class ServiceManagerRefactorWithDelegete(Func<IProductServices> productFactory,Func<IBasketService> basketFactory,Func<IAuthenticationService> authenticationServiceFactory,Func<IOrderService> orderFactory,Func<IPaymentService> paymentFactory) : IServicesManager
    {
        public IProductServices ProductServices => productFactory.Invoke();

        public IBasketService BasketService => basketFactory.Invoke();

        public IAuthenticationService AuthenticationService => authenticationServiceFactory.Invoke();

        public IOrderService OrderService => orderFactory.Invoke();

        public IPaymentService paymentService => paymentFactory.Invoke();
    }

}
