using AutoMapper;
using Domain.Contract;
using Domain.Exceptions;
using Domain.Module.BasketModule;
using ServiceAbstraction.Services;
using Shared.Dto.BasketMduleDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation
{
    public class BasketService(IBasketRepositiory basket,IMapper mapper) : IBasketService
    {
        public async Task<CustomerBasketDto> CreateOrUpdateAsync(CustomerBasketDto customerBasketDto)
        {
          var Basket=  mapper.Map<CustomerBasketDto,CustomerBasket>(customerBasketDto);
            var createorupdate = await basket.CreateOrUpdateAsync(Basket);
            if (createorupdate != null)
            {
                return await GetBasketAsync(customerBasketDto.Id);
            }
            else
                throw new Exception("Can Not Create Or Update Basket Now");
        }

        public async Task<bool> DeleteBasketAsync(string key)
        {
          return await basket.DeleteBasketAsync(key);
        }

        public async Task<CustomerBasketDto> GetBasketAsync(string key)
        {
            var Basket= await basket.GetBasketAsync(key);
            if (Basket is not null)
            {
                return mapper.Map<CustomerBasket, CustomerBasketDto>(Basket);
            }
            else
                throw new NotFoundBasket(key);

        }
    }
}
