using Shared;
using Shared.DataTransferObject.ProductDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
	public interface IProductService
	{
		Task<IEnumerable<ProductDto>> GetAllProductsAsync(ProductQueryParams queryParams);
		Task<ProductDto?> GetProductByIdAsync(int id);
		Task<IEnumerable<TypeDto>> GetAllTypesAsync();
		Task<IEnumerable<BrandDto>> GetAllBrandsAsync();

	}
}
