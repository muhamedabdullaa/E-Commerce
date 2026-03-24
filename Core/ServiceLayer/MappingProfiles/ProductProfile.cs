using AutoMapper;
using DomainLayer.Models.ProductModule;
using Shared.DataTransferObject.ProductDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.MappingProfiles
{
	public class ProductProfile : Profile
	{
		public ProductProfile()
		{
			CreateMap<Product, ProductDto>()
				.ForMember(dist => dist.BrandName , Options => Options.MapFrom(src => src.ProductBrand.Name))
				.ForMember(dist => dist.TypeName , Options => Options.MapFrom(src => src.ProductType.Name))
				.ForMember(dist => dist.PictureUrl , Options => Options.MapFrom<PictureUrlResolver>())	;
			CreateMap<ProductBrand, BrandDto>();
			CreateMap<ProductType,TypeDto>();

		}
	}
}
