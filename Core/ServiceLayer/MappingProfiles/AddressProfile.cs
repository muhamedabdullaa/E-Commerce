using AutoMapper;
using DomainLayer.Models.Identity;
using DomainLayer.Models.OrderModule;
using Shared.DataTransferObject.IdentityAddress;
using Shared.DataTransferObject.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.MappingProfiles
{
	internal class AddressProfile : Profile
	{
		public AddressProfile()
		{
			CreateMap<IdentityAddress, AddressDto>().ReverseMap();
			CreateMap<OrderAddressDto, Address>().ReverseMap();

			
		}
	}
}
