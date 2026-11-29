using Domain.Module;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation.Specifications
{
    public class ProductCountSpecification:BaseSpecification<Product,int>
    {
        public ProductCountSpecification(ProductQueryParameter queryParameter) : base(p =>
        (!queryParameter.brandid.HasValue || p.BrandId == queryParameter.brandid) &&
        (!queryParameter.typeid.HasValue || p.TypeId == queryParameter.typeid) &&
        (string.IsNullOrEmpty(queryParameter.Search) || p.Name.ToLower().Contains(queryParameter.Search)))
        {
            
        }
    }
}
