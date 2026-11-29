using Domain.Contract;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.ImplementInterface.Repositiory
{
    public class CacheRepositiory(IConnectionMultiplexer connectionMultiplexer) : ICacheRepositiory
    {
        private readonly IDatabase database=connectionMultiplexer.GetDatabase();
        public async Task<string> GetAsync(string cachekey)
        {
           var cachevalue= await database.StringGetAsync(cachekey);
            return cachevalue.IsNullOrEmpty ? null : cachevalue.ToString();
        }

        public async Task SetAsync(string Cashekey, string cachevalue, TimeSpan timetolive)
        {
            await database.StringSetAsync(Cashekey, cachevalue, timetolive);
        }
    }
}
