using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public sealed class AddressNotFoundExcepetion(string username):NotFoundExcepetion($"User with{username} not have address")
    {
    }
}
