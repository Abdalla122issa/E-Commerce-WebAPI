using Domain.Module.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation.Specifications
{
    public class OrderSpecification:BaseSpecification<Order,Guid>
    {
        public OrderSpecification(string email):base(p=>p.UserEmail==email)
                {
            AddInclude(p => p.DeliveryMethod);
            AddInclude(p => p.Items);
                    
                }
        public OrderSpecification(Guid id):base(p=>p.Id==id)
                {
            AddInclude(p => p.DeliveryMethod);
            AddInclude(p => p.Items);

        }
    }
}
