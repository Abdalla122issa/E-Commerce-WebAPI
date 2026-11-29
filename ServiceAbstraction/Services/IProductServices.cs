using Shared;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction.Services
{
    public interface IProductServices
    {
        Task<PaginationResponse<ProductDto>> GetAllProductsAsync(ProductQueryParameter queryParameter);
        Task<ProductDto> GetProductByIdAsync(int id);
        Task<IEnumerable<BrandDto>> GetAllBrandAsync();
        Task<IEnumerable<TypeDto>> GetAllTypeAsync();


    }
}
