using AutoMapper;
using Domain.Module.OrderModule;
using Shared.Dto.AuthenticationDto;
using Shared.Dto.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation.MappingProfile
{
    public class OrderProfile:Profile
    {
        public OrderProfile()
                {
            CreateMap<AddressDto, OrderAddress>().ReverseMap();
            CreateMap<Order,OrderToReturnDto>()
                .ForMember(d=>d.DeliveryMethod,s=>s.MapFrom(s=>s.DeliveryMethod.ShortName))
                .ForMember(d=>d.OrderStatus,s=>s.MapFrom(s=>s.OrderStatus.ToString()));
            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(d => d.PictureUrl, s => s.MapFrom(s => s.Product.PictureUrl))
                .ForMember(d => d.ProductName, s => s.MapFrom(s => s.Product.ProductName));
            CreateMap<DeliveryMethod, DeliveryMethodDto>();

                }
    }
}
