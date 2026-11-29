using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Attribute;
using ServiceAbstraction.Services;
using Shared;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("Api/[Controller]")]
    public class ProductController( IServicesManager _servicesManager):ControllerBase
    {
        //get all product
        [HttpGet]
        [Authorize]
        [Cache]
        public async Task<ActionResult<PaginationResponse<ProductDto>>> GetAllProducts([FromQuery]ProductQueryParameter queryParameter)
        {
            var products =await _servicesManager.ProductServices.GetAllProductsAsync(queryParameter);
            return Ok(products);
        }
        //get product by id
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var product = await _servicesManager.ProductServices.GetProductByIdAsync(id);
            return Ok(product);
        }
        //get all brand
        [HttpGet("Brands")]
        public async Task<ActionResult<IEnumerable< BrandDto>>> GetAllBrands()
        {
            var brand= await _servicesManager.ProductServices.GetAllBrandAsync();
            return Ok(brand);
        }
        //get all type
        [HttpGet("types")]
        public async Task<ActionResult<IEnumerable<TypeDto>>> GetAllTypes()
        {
            var type = await _servicesManager.ProductServices.GetAllTypeAsync();
            return Ok(type);
        }
    }
}
