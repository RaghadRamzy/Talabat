using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.Api.DTOs;
using Talabat.Api.Errors;
using Talabat.Application.Interfaces;
using Talabat.Domain.Entities;


namespace Talabat.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : BaseApiController
    {
        private readonly IGenericRepository<Product> productRepoo;
        private readonly IGenericRepository<ProductBrand> brandRepoo;
        private readonly IGenericRepository<ProductType> typeRepoo;
        private readonly IMapper mapper;

        public ProductsController(IGenericRepository<Product>ProductRepoo, IGenericRepository<ProductBrand> brandRepoo, IGenericRepository<ProductType> typeRepoo, IMapper mapper)
        {
            productRepoo = ProductRepoo;
            this.brandRepoo = brandRepoo;
            this.typeRepoo = typeRepoo;
            this.mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProductToReturnDTO>>>GetProducts()
        {
            var products = await productRepoo.GetAllAsync();
            if(products== null) return NotFound( new ApiResponse(404)); // i am using api response
            return Ok(mapper.Map<IReadOnlyList<ProductToReturnDTO>>(products)); 
        }

        [HttpGet("{id}")]
        public async Task <ActionResult<ProductToReturnDTO>>GetById(int id)
        {
            var product = await productRepoo.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            return Ok(mapper.Map<Product,ProductToReturnDTO>(product));
        }

        [HttpPost]
        public async Task<ActionResult> Create(Product product)
        {
            await productRepoo.Add(product);

            return CreatedAtAction(nameof(GetById),new { id = product.Id }, product);
        }

        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<ProductBrand>>> Getbrands()
        {
            var brands = await brandRepoo.GetAllAsync();
            if (brands == null) return NotFound(new ApiResponse(404)); 
            return Ok(brands);
        }

        [HttpGet("Types")]
        [ProducesResponseType(statusCode:200)]
        [ProducesResponseType(typeof(ApiResponse),statusCode: 404)]
        public async Task<ActionResult<IReadOnlyList<ProductType>>> Gettypes()
        {
            var types = await typeRepoo.GetAllAsync();
            if (types == null) return NotFound(new ApiResponse(404)); 
            return Ok(types);
        }

    }
}
