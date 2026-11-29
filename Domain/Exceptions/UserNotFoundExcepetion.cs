using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public sealed class UserNotFoundExcepetion(string email):NotFoundExcepetion($"User with Email:{email}Not Found")
    {
    }
}
