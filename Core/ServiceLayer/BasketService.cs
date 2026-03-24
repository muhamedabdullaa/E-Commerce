using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models.BasketModule;
using ServiceAbstraction;
using Shared.DataTransferObject.BasketDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer
{
	public class BasketService(IBasketRepository basketRepository , IMapper mapper) : IBasketService
	{
		public async Task<BasketDto> CreateOrUpdateBasketAsync(BasketDto basket)
		{
			var CustomerBasket = mapper.Map<CustomerBasket>(basket);
			var CreatedOrUpdated = await basketRepository.CreateOrUpdateBasketAsync(CustomerBasket);
			if (CreatedOrUpdated is not null)
				return await GetBasketAsync(basket.Id);
			else
				throw new Exception("Can Not Created Or Updated Now , Try Again Later");
		}

		public async Task<bool> DeleteBasketAsync(string key) => await basketRepository.DeleteBasketAsync(key);

		

		public async Task<BasketDto> GetBasketAsync(string key)
		{
			var basket = await basketRepository.GetBasketAsync(key);
			if (basket is not null)
				return mapper.Map<BasketDto>(basket);
			else
				throw new Exception("Basket Not Found");
		}
	}
}
