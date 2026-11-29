using Domain.Module.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation.Specifications
{
    public class OrderWithPaymentIntentIdSpecification:BaseSpecification<Order,Guid>
    {
        public OrderWithPaymentIntentIdSpecification( string paymentintent):base(o=>o.PaymentIntent==paymentintent)
                {
                    
                }
    }
}
