using DomainLayer.Models.ProductModule;
using Shared;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.Specification
{
	internal class ProductSpecificationWithBrandAndType : BaseSpecification<Product, int>
	{
		// Get All Products With Brands And Types
		public ProductSpecificationWithBrandAndType(ProductQueryParams queryParams)
			: base(P => (!queryParams.BrandId.HasValue || P.ProductBrandId == queryParams.BrandId)
			&& (!queryParams.TypeId.HasValue || P.ProductTypeId == queryParams.TypeId)
			&& (string.IsNullOrWhiteSpace(queryParams.SearchValue) || P.Name.ToLower().Contains(queryParams.SearchValue.ToLower()))
			)
			//Where(P.BrandId == BrandId && P.TypeId == TypeId)
		{
			AddIncludes(P => P.ProductBrand);
			AddIncludes(P => P.ProductType);

			switch (queryParams.sortingOptions)
			{
				case ProductSortingOptions.NameAsc:
					AddOrderBy(P => P.Name);
					break;
				case ProductSortingOptions.NameDesc:
					AddOrderByDesc(P => P.Name);
					break;
				case ProductSortingOptions.PriceAsc:
					AddOrderBy(P => P.Price);
					break;
				case ProductSortingOptions.PriceDesc:
					AddOrderByDesc(P => P.Price);
					break;
				default:
					
					break;
			}
			ApplyPagination(queryParams.PageSize,queryParams.PageIndex);
		}
		// Get Product By Id
		public ProductSpecificationWithBrandAndType(int id) :base(p=>p.Id == id)
		{
			AddIncludes(P => P.ProductBrand);
			AddIncludes(P => P.ProductType);

		}
	}
}
