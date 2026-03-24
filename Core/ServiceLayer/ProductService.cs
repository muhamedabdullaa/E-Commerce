using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models.ProductModule;
using ServiceAbstraction;
using ServiceLayer.Specification;
using Shared;
using Shared.DataTransferObject.ProductDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer
{
	public class ProductService : IProductService
	{
		private readonly IUnitOfWork unitOfWork;
		private readonly IMapper mapper;

		public ProductService(IUnitOfWork unitOfWork , IMapper _mapper)
		{
			this.unitOfWork = unitOfWork;
			mapper = _mapper;
		}
		public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
		{
			
			var Brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
			var BrandDto = mapper.Map<IEnumerable<BrandDto>>(Brands);
			return BrandDto;
		}

		public async Task<IEnumerable<ProductDto>> GetAllProductsAsync(ProductQueryParams queryParams)
		{
			var Specification = new ProductSpecificationWithBrandAndType( queryParams);
			var Products = await unitOfWork.GetRepository<Product, int>().GetAllAsync(Specification);
			
			var ProductsDto = mapper.Map<IEnumerable<ProductDto>>(Products);
			return ProductsDto;
			
		}

		

		public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
		{
			var Types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
			
			var TypesDto = mapper.Map<IEnumerable<TypeDto>>(Types);
			return TypesDto;
		}

		public async Task<ProductDto?> GetProductByIdAsync(int id)
		{
			var Specification = new ProductSpecificationWithBrandAndType(id);
			var Product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(Specification);
		
			var ProductDto = mapper.Map<ProductDto>(Product);
			return ProductDto;
		}
	}
}
