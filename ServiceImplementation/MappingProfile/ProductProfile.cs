using AutoMapper;
using Domain.Module;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation.MappingProfile
{
    public class ProductProfile:Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductName, BrandDto>();
            CreateMap<Product, ProductDto>()
                .ForMember(d=>d.Price,o=>o.MapFrom(o=>o.Price))
                .ForMember(d=>d.BrandName,o=>o.MapFrom(o=>o.productName.Name))
                .ForMember(d => d.TypeName, o => o.MapFrom(o => o.productType.Name));
            CreateMap<ProductType, TypeDto>();
        }
    }
}
