using Domain.Module.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contract
{
    public interface IBasketRepositiory
    {
        //get basket
       Task< CustomerBasket?> GetBasketAsync(string key);
        //create or update
        Task<CustomerBasket?> CreateOrUpdateAsync(CustomerBasket customerBasket,TimeSpan? TimeToLive=null);
        //delete basket
        Task<bool> DeleteBasketAsync(string key);
    }
}
