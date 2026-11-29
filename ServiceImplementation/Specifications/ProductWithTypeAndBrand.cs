using Domain.Module;
using Shared;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation.Specifications
{
    internal class ProductWithTypeAndBrand:BaseSpecification<Product,int>
    {
        public ProductWithTypeAndBrand(int id):base(p=>p.Id==id)
        {
            AddInclude(p => p.productName);
            AddInclude(p => p.productType);
                
        }
        public ProductWithTypeAndBrand( ProductQueryParameter queryParameter):base(p=>
            (!queryParameter.brandid.HasValue||p.BrandId==queryParameter.brandid)&&
            (!queryParameter.typeid.HasValue ||p.TypeId== queryParameter.typeid)&&
            (string.IsNullOrEmpty(queryParameter.Search)||p.Name.ToLower().Contains(queryParameter.Search.ToLower())))
            
        {
            AddInclude(p => p.productName);
            AddInclude(p => p.productType);

            //sorting
            switch (queryParameter.sorting) {
                case ProductSorting.NameAsc:
                    AddOrderAsc(p => p.productName);
                    break;
                case ProductSorting.NameDesc:
                    AddOrderDesc(p => p.productName);
                    break;
                case ProductSorting.PriceAsc:
                    AddOrderAsc(p => p.Price);
                    break;
                case ProductSorting.PriceDesc:
                    AddOrderDesc(p => p.Price);
                    break;
                default:
                    break;
            
            
            }
            //pagination for product
            ApplyPagination(queryParameter.PageSize, queryParameter.PageIndex);
        }
    }
}
