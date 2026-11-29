using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contract
{
    public interface ICacheRepositiory
    {
        //get
        Task<string?> GetAsync(string cachekey);
        //set
        Task SetAsync(string cashekey, string cachevalue, TimeSpan timetolive);
    }
}
