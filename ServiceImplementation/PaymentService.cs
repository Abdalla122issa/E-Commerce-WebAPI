using AutoMapper;
using Domain.Contract;
using Domain.Exceptions;
using Domain.Module;
using Domain.Module.OrderModule;
using Microsoft.Extensions.Configuration;
using ServiceAbstraction.Services;
using ServiceImplementation.Specifications;
using Shared.Dto.BasketMduleDto;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Product = Domain.Module.Product;

namespace ServiceImplementation
{
    public class PaymentService(IConfiguration configuration,IBasketRepositiory basketRepositiory,IUnitOfWork unitOfWork,IMapper mapper) : IPaymentService
    {
        public async Task<CustomerBasketDto> CreateORUpdatePaymentIntentAsync(string basketid)
        {
            //Configuration stripe install package stripe.net
            StripeConfiguration.ApiKey = configuration["StripeSetting:SecretKey"];
            //get basket by basketid
            var basket = await basketRepositiory.GetBasketAsync(basketid)??throw new NotFoundBasket(basketid);
            //get ammount =item price +deliverymethod price
            foreach(var item in basket.Items)
            {
                var product =await unitOfWork.GetRepositiory<Product, int>().GetByIdAsync(item.Id) ?? throw new ProductNotFound(item.Id);
                item.Price = product.Price;
            }
            ArgumentNullException.ThrowIfNull(basket.DeliveryMethodId);
            var deliverymethod = await unitOfWork.GetRepositiory<DeliveryMethod, int>().GetByIdAsync(basket.DeliveryMethodId.Value) ??
                throw new DeliveryMethodNotFoundExcepetion(basket.DeliveryMethodId.Value);
            basket.ShippingPrice = deliverymethod.Price;
            var basketamount = (long)(basket.Items.Sum(p=>p.Quantity*p.Price)+deliverymethod.Price) * 100;
            //creat or update paymentintent
            var paymentservice = new PaymentIntentService();
            if(basket.PaymentIntentId is null)//create
            {
                var option = new PaymentIntentCreateOptions()
                {
                    Amount = basketamount,
                    Currency = "USD",
                    AllowedPaymentMethodTypes = ["card"]
                };
                var paymentintent = await paymentservice.CreateAsync(option);
                basket.PaymentIntentId = paymentintent.Id;
                basket.ClientSecret = paymentintent.ClientSecret;

            }
            else//update
            {
                var option = new PaymentIntentUpdateOptions() { Amount = basketamount };
                await paymentservice.UpdateAsync(basket.PaymentIntentId,option);

            }
            await basketRepositiory.CreateOrUpdateAsync(basket);
            return mapper.Map<CustomerBasketDto>(basket);
        }

        public async Task UpdateOrderPaymentStatus(string jsonrequest, string stripehearder)
        {
            var endpointsecret = configuration["StripeSetting: EndPointSecret"];
            var stripeevent = EventUtility.ConstructEvent(jsonrequest, stripehearder, endpointsecret);
            var paymentintent = stripeevent.Data.Object as PaymentIntent;
            switch (stripeevent.Type)
            {
                case EventTypes.PaymentIntentPaymentFailed:
                   await UpdatePaymentFailedAsync(paymentintent.Id);
                    break;
                case EventTypes.PaymentIntentSucceeded:
                    await UpdatePaymentSuccessAsync(paymentintent.Id);
                    break;
                default:
                    Console.WriteLine("UnHandl Event");
                    break;
            }
        }

        private async Task UpdatePaymentSuccessAsync(string id)
        {
            var order = await unitOfWork.GetRepositiory<Order, Guid>().GetByIdAsync(new OrderWithPaymentIntentIdSpecification(id));
            if (order is null) return;
            order.OrderStatus = OrderStatus.PaymentRecived;
            unitOfWork.GetRepositiory<Order, Guid>().Update(order);
            await unitOfWork.SaveChangesAsync();

        }

        private async Task UpdatePaymentFailedAsync(string id)
        {
            var order =await unitOfWork.GetRepositiory<Order, Guid>().GetByIdAsync(new OrderWithPaymentIntentIdSpecification(id));
            if (order is null) return;

            order.OrderStatus = OrderStatus.PaymentFailed;
            unitOfWork.GetRepositiory<Order, Guid>().Update(order);
            await unitOfWork.SaveChangesAsync();

        }
    }
}
