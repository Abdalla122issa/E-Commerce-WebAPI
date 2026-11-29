using Shared.Dto.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction.Services
{
    public interface IOrderService
    {
        //creat order
        Task<OrderToReturnDto> CreatOrder(OrderDto orderDto, string email);
        //get all deliverymethod
        Task<IEnumerable<DeliveryMethodDto>> GetAllDeliveryMethodAsync();
        // get all order by email
        Task<IEnumerable<OrderToReturnDto>> GetAllOrderasync(string email);
        //get order by id
        Task<OrderToReturnDto> GetOrderaByIdsync(Guid id);


    }
}
