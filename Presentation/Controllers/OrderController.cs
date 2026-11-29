using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction.Services;
using Shared.Dto.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("Api/[Controller]")]
    public class OrderController(IServicesManager servicesManager):ControllerBase
    {
        // creat order
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderToReturnDto>> CreatOrder(OrderDto orderDto)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var result =await servicesManager.OrderService.CreatOrder(orderDto, email);
            return Ok(result);
        }
        //get delivery method
        [HttpGet("DeliveryMethod")]
        public async Task<ActionResult<IEnumerable<DeliveryMethodDto>>> GetDeliveryMethod()
        {
            var result =await servicesManager.OrderService.GetAllDeliveryMethodAsync();
            return Ok(result);
        }
        //get  all order by email
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderToReturnDto>>> GetAllOrders()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var result =await servicesManager.OrderService.GetAllOrderasync(email);
            return Ok(result);
        }
        [HttpGet("{Id:Guid}")]
        public async Task<ActionResult<OrderToReturnDto>> GetOrderById(Guid id)
        {
            var result = await servicesManager.OrderService.GetOrderaByIdsync(id);
            return Ok(result);
        }
    }
}
