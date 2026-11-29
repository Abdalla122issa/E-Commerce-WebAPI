using AutoMapper;
using Domain.Contract;
using Domain.Exceptions;
using Domain.Module;
using ServiceAbstraction.Services;
using ServiceImplementation.Specifications;
using Shared;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation
{
    public class ProductServices(IUnitOfWork _unitOfWork,IMapper _mapper) : IProductServices
    {
        public async Task<IEnumerable<BrandDto>> GetAllBrandAsync()
        {
            // get repositiory of tentity
            var repo = _unitOfWork.GetRepositiory<ProductName, int>();
            var brand = await repo.GetAllAsync();
            var brandmapper=_mapper.Map<IEnumerable<ProductName>,IEnumerable<BrandDto>>(brand);
            return brandmapper;

        }

        public async Task<PaginationResponse<ProductDto>> GetAllProductsAsync(ProductQueryParameter queryParameter)
        {
            var specification = new ProductWithTypeAndBrand(queryParameter);
            var repo = _unitOfWork.GetRepositiory<Product, int>();
            var product =  await repo.GetAllAsync(specification);
            var data=_mapper.Map<IEnumerable<Product>,IEnumerable<ProductDto>>(product);
            var productsize = product.Count();
            var productspecification = new ProductCountSpecification(queryParameter);
            var productcount = await repo.CountAsync(productspecification);
           
            return new PaginationResponse<ProductDto>(queryParameter.PageIndex,productsize,productcount,data);
        }

        public async Task<IEnumerable<TypeDto>> GetAllTypeAsync()
        {
            var repo = _unitOfWork.GetRepositiory<ProductType, int>();
            var type = await repo.GetAllAsync();
            var typemapper = _mapper.Map<IEnumerable<ProductType>, IEnumerable<TypeDto>>(type);
            return typemapper;
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var specification = new ProductWithTypeAndBrand(id);

            var repo = _unitOfWork.GetRepositiory<Product, int>();
            var product = await repo.GetByIdAsync(specification);
            if (product is null)
            {
                throw new ProductNotFound(id);
            }
            var productmapper = _mapper.Map<Product, ProductDto>(product);
          
            return productmapper;
        }
    }
}
