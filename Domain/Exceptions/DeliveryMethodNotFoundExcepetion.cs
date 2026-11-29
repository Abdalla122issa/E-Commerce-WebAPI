using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public class DeliveryMethodNotFoundExcepetion(int Id):NotFoundExcepetion($"Delivery Method with id:{Id} Not Found")
    {
    }
}
