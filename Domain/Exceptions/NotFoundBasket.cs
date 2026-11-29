using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public class NotFoundBasket(string key):NotFoundExcepetion($"Basket with key{key} Not Found")
    {
    }
}
