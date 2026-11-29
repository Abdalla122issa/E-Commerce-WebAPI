using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction.Services;
using Shared.Dto.BasketMduleDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("Api/[Controller]")]
    public class BasketController(IServicesManager services):ControllerBase
    {
        //get
        [Authorize]
        [HttpGet]
        public async Task<ActionResult> GetBasket(string Key)
        {
            var basket=await services.BasketService.GetBasketAsync(Key);
            return Ok(basket);

        }
        //create or update
        [Authorize]
        [HttpPost]
        public async Task<ActionResult> CreateOrUpdateBasket(CustomerBasketDto basket) 
        {
            var Basket=await services.BasketService.CreateOrUpdateAsync(basket);
            return Ok(Basket);
        
        }
        //delete
        [HttpDelete("{key}")]
        public async Task<ActionResult>DeleteBasket(string key)
        {
            var basket =await services.BasketService.DeleteBasketAsync(key);
            return Ok(basket);
        }
    }
}
