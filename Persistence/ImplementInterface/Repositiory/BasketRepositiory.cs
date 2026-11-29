using Domain.Contract;
using Domain.Module.BasketModule;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistence.ImplementInterface.Repositiory
{
    public class BasketRepositiory(IConnectionMultiplexer connection) : IBasketRepositiory
    {
        private readonly IDatabase _database = connection.GetDatabase();
        public async Task<CustomerBasket?> CreateOrUpdateAsync(CustomerBasket customerBasket, TimeSpan? TimeToLive = null)
        {
            var jsonbasket=JsonSerializer.Serialize(customerBasket);
          var iscreateorupdate= await _database.StringSetAsync(customerBasket.Id, jsonbasket, TimeToLive ?? TimeSpan.FromDays(30));
            if (iscreateorupdate)
                return await GetBasketAsync(customerBasket.Id);
            else return null;
        }

        public async Task<bool> DeleteBasketAsync(string key)
        {
            return await _database.KeyDeleteAsync(key);
        }

        public async Task<CustomerBasket?> GetBasketAsync(string key)
        {
              var basket= await _database.StringGetAsync(key);
                if(basket.IsNullOrEmpty )
            {
                return null;
            }
            return JsonSerializer.Deserialize<CustomerBasket>(basket);
        }
    }
}
