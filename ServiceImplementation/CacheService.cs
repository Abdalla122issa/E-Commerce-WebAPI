using Domain.Contract;
using ServiceAbstraction.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ServiceImplementation
{
    public class CacheService(ICacheRepositiory cacheRepositiory) : ICacheService
    {
        public async Task<string> GetAsync(string cacheKey)
        {
            return await cacheRepositiory.GetAsync(cacheKey);
        }

        public async Task SetAsync(string cacheKey, object cachevalue, TimeSpan timetolive)
        {
            var value = JsonSerializer.Serialize(cachevalue);

            await cacheRepositiory.SetAsync(cacheKey, value, timetolive);
        }
    }
}
