using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DataTransferObject.BasketDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
	[ApiController]
	[Route("api/[Controller]")]
	public class BasketController(IServiceManager serviceManager) : ControllerBase
	{
		[HttpGet]
		public async Task<ActionResult<BasketDto>> GetBasket(string key)
		{
			var basket = await serviceManager.BasketService.GetBasketAsync(key);
			return Ok(basket);
		}
		[HttpPost]
		public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basketDto)
		{
			var basket = await serviceManager.BasketService.CreateOrUpdateBasketAsync(basketDto);
			return Ok(basket);
		}
		[HttpDelete("{key}")]
		public async Task<ActionResult<bool>> DeleteBasket(string key)
		{
			var basket = await serviceManager.BasketService.DeleteBasketAsync(key);
			return Ok(basket);
		}
	}
}
