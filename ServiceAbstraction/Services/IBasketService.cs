using Shared.Dto.BasketMduleDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction.Services
{
    public interface IBasketService
    {
        //get
        Task<CustomerBasketDto> GetBasketAsync(string key);
        //delete
        Task<bool> DeleteBasketAsync(string key);
        //create or update
        Task<CustomerBasketDto> CreateOrUpdateAsync(CustomerBasketDto customerBasketDto);
    }
}
