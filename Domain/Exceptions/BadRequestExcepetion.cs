using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public class BadRequestExcepetion(List<string> erros):Exception("Validation Failed!")
    {
        public List<string> Errors { get; } = erros;
    }
}
