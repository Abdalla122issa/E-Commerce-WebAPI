using AutoMapper;
using Domain.Contract;
using Domain.Exceptions;
using Domain.Module;
using Domain.Module.OrderModule;
using ServiceAbstraction.Services;
using ServiceImplementation.Specifications;
using Shared.Dto.AuthenticationDto;
using Shared.Dto.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation
{
    public class OrderService(IMapper mapper,IBasketRepositiory basketRepositiory,IUnitOfWork unitOfWork) : IOrderService
    {
        public async Task<OrderToReturnDto> CreatOrder(OrderDto orderDto, string email)
        {
            // map addressdto to order address
            var address = mapper.Map<AddressDto, OrderAddress>(orderDto.Address);
            //get basket
            var basket=await basketRepositiory.GetBasketAsync(orderDto.BasketId)?? throw new NotFoundBasket(orderDto.BasketId);

            ArgumentNullException.ThrowIfNull(basket.PaymentIntentId);
            var orderrepo = unitOfWork.GetRepositiory<Order, Guid>();
            var orderspec = new OrderWithPaymentIntentIdSpecification(basket.PaymentIntentId);
            var existingorder = await orderrepo.GetByIdAsync(orderspec);
            if (existingorder is not null) orderrepo.Delete(existingorder);
            //create order item list
            List<OrderItem> OrderItems = [];
            var productrepo = unitOfWork.GetRepositiory<Product, int>();
            foreach (var item in basket.Items)
            {
                var product = await productrepo.GetByIdAsync(item.Id) ?? throw new ProductNotFound(item.Id);
                var orderitem = new OrderItem()
                {
                    Product = new ProductItemOrder()
                    {
                        productId = product.Id,
                        ProductName = product.Name,
                        PictureUrl = product.PictureUrl,
                    },
                    Price=product.Price,
                    Quantity=item.Quantity,                    
                };
                OrderItems.Add(orderitem);
            }
            //get deliverymethod
            var deliverymethod=await unitOfWork.GetRepositiory<DeliveryMethod, int>().GetByIdAsync(orderDto.DeliveryMethodId)??
                throw new DeliveryMethodNotFoundExcepetion(orderDto.DeliveryMethodId);
            //get subtotal
            var subtotal = OrderItems.Sum(p => p.Quantity * p.Price);
            var order = new Order(email, address, deliverymethod, OrderItems, subtotal,basket.PaymentIntentId);
             await unitOfWork.GetRepositiory<Order,Guid>().AddAsync(order);
             await unitOfWork.SaveChangesAsync();
            return mapper.Map<Order, OrderToReturnDto>(order);


        }

        public async Task<IEnumerable<DeliveryMethodDto>> GetAllDeliveryMethodAsync()
        {
            var deliverymethod =await unitOfWork.GetRepositiory<DeliveryMethod, int>().GetAllAsync();
            return mapper.Map<IEnumerable<DeliveryMethod>,IEnumerable< DeliveryMethodDto>>(deliverymethod);
        }

        public async Task<IEnumerable<OrderToReturnDto>> GetAllOrderasync(string email)
        {
            var spec=new OrderSpecification(email);
            var order =await unitOfWork.GetRepositiory<Order, Guid>().GetAllAsync(spec);
            return mapper.Map<IEnumerable<Order>, IEnumerable<OrderToReturnDto>>(order);
        }

        public async Task<OrderToReturnDto> GetOrderaByIdsync(Guid id)
        {
            var spec = new OrderSpecification(id);

            var order =await unitOfWork.GetRepositiory<Order, Guid>().GetByIdAsync(id);
            return mapper.Map<Order, OrderToReturnDto>(order);

        }
    }
}
