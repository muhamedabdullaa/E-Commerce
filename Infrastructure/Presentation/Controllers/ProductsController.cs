using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared;
using Shared.DataTransferObject.ProductDtos;
using Shared.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
	[ApiController]
	[Route("api/[Controller]")]//BaseUrl/api/Products
	public class ProductsController(IServiceManager serviceManager) : ControllerBase
	{
		//[Authorize(AuthenticationSchemes ="Bearer")]
		//[CachedAttribute(300)]
		[HttpGet]
		public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllProducts([FromQuery] ProductQueryParams queryParams)
		{
			var products = await serviceManager.ProductService.GetAllProductsAsync(queryParams);
			return Ok(products);

		}
		[HttpGet("{id:int}")]
		public async Task<ActionResult<ProductDto>> GetProduct(int id)
		{
			var product = await serviceManager.ProductService.GetProductByIdAsync(id);
			return Ok(product);
		}
		[HttpGet("types")]
		public async Task<ActionResult<TypeDto>> GetTypes()
		{
			var types = await serviceManager.ProductService.GetAllTypesAsync();
			return Ok(types);
		}
		[HttpGet("brands")]
		public async Task<ActionResult<BrandDto>> Getbrands()
		{
			var brands = await serviceManager.ProductService.GetAllBrandsAsync();
			return Ok(brands);
		}
	}
}
