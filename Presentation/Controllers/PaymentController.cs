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
    public class PaymentController(IServicesManager servicesManager):ControllerBase
    {
        [Authorize]
        [HttpPost("{basketid}")]
        public async Task<ActionResult<CustomerBasketDto>>CreateOrUpdatePaymentIntent(string basketid)
        {
            var result=await servicesManager.paymentService.CreateORUpdatePaymentIntentAsync(basketid);
            return Ok(result);

        }
        [AllowAnonymous]
        [HttpPost("Webhook")]
        public async Task<ActionResult> Webhook()
        {
            var json =await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            //logic
            await servicesManager.paymentService.UpdateOrderPaymentStatus(json, Request.Headers["Stripe-Signature"]);

            return new EmptyResult();
        }

    }
}
