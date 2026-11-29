using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction.Services
{
    public interface ICacheService
    {
        //get
        Task<string?> GetAsync(string cacheKey);
        //set
        Task SetAsync(string cacheKey, object cachevalue,TimeSpan timetolive);
    }
}
