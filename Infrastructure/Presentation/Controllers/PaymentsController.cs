using AutoMapper;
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
	public class PaymentsController : ControllerBase
	{
		private readonly IPayementService _payementService;
		private readonly IMapper _mapper;

		public PaymentsController(IPayementService payementService , IMapper mapper)
		{
			_payementService = payementService;
			_mapper = mapper;
		}
		[HttpPost]
		public async Task<ActionResult<BasketDto>> CreateOrUpdatePaymentIntent(string basketId)
		{
			var Basket = await _payementService.CreateOrUpdatePaymentIntent(basketId);
			if (Basket == null) return BadRequest("Basket Not Found");
			var mappedBasket = _mapper.Map<BasketDto>(Basket);
			return Ok(mappedBasket);
		}
	}
}
