using AutoMapper;
using DomainLayer.Models.OrderModule;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DataTransferObject.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
	[ApiController]
	[Route("api/[Controller]")]//BaseUrl/api/Products
	public class OrderController(IServiceManager serviceManager , IMapper mapper) : ControllerBase
	{
		[HttpPost]
		public async Task<ActionResult<Order>> CreateOrderAsync(OrderDto orderDto)
		{
			var address = mapper.Map<OrderAddressDto, Address>(orderDto.ShippingAddress);
			var order = await serviceManager.OrderService.CreateOrderAsync(orderDto.BuyerEmail,orderDto.BasketId,orderDto.DeliveryMethodId,address);
			if (order is null) return BadRequest("Order Can Not Be Created");
			return Ok(order);
		}
	}
}
