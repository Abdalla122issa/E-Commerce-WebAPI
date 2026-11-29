using Shared.Dto.BasketMduleDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction.Services
{
    public interface IPaymentService
    {
        Task<CustomerBasketDto> CreateORUpdatePaymentIntentAsync(string basketid);
        Task UpdateOrderPaymentStatus(string jsonrequest, string stripehearder);
    }
}
