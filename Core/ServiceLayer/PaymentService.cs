using DomainLayer.Contracts;
using DomainLayer.Models.BasketModule;
using DomainLayer.Models.OrderModule;
using DomainLayer.Models.ProductModule;
using Microsoft.Extensions.Configuration;
using ServiceAbstraction;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Product = DomainLayer.Models.ProductModule.Product;

namespace ServiceLayer
{
	public class PaymentService : IPayementService
	{
		private readonly IConfiguration _configuration;
		private readonly IBasketRepository _basketRepository;
		private readonly IUnitOfWork _unitOfWork;

		public PaymentService(IConfiguration configuration , IBasketRepository basketRepository , IUnitOfWork unitOfWork)
		{
			_configuration = configuration;
			_basketRepository = basketRepository;
			_unitOfWork = unitOfWork;
		}
		public async Task<CustomerBasket?> CreateOrUpdatePaymentIntent(string basketId)
		{
			StripeConfiguration.ApiKey = _configuration["StripeKeys:Secretkey"];
			// Get Basket
			var basket = await _basketRepository.GetBasketAsync(basketId);
			if (basket == null) return null;
			// Calculate SubTotal
			var shippingPrice = 0M;
			if (basket.DeliveryMethodId.HasValue)
			{
				var DeliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod,int>().GetByIdAsync(basket.DeliveryMethodId.Value);
				shippingPrice = DeliveryMethod.Cost;
			}
			
			if(basket.Items.Count > 0)
			{
				foreach(var item in basket.Items)
				{

					var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(item.Id);
					if (item.Price != product.Price)
						item.Price = product.Price;
				}
				
			}
			var subTotal = basket.Items.Sum(item => item.Price * item.Quantity);
			// Create PaymentIntent
			
			var Service = new PaymentIntentService();
			PaymentIntent paymentIntent;
			//Create
			if (string.IsNullOrEmpty(basket.PaymentIntentId))
			{
				var Options = new PaymentIntentCreateOptions()
				{
					Amount = (long)subTotal * 100 + (long)shippingPrice * 100,
					Currency = "usd",
					PaymentMethodTypes = new List<string>() { "card" }
				};
				paymentIntent = await Service.CreateAsync(Options);
				basket.PaymentIntentId = paymentIntent.Id;
				basket.ClientSecret = paymentIntent.ClientSecret;
			}
			//update
			else
			{
				var Options = new PaymentIntentUpdateOptions()
				{
					Amount = (long)subTotal * 100 + (long)shippingPrice * 100,
					
				};
				paymentIntent = await Service.UpdateAsync(basket.PaymentIntentId,Options);
				basket.PaymentIntentId = paymentIntent.Id;
				basket.ClientSecret = paymentIntent.ClientSecret;
			}
			await _basketRepository.CreateOrUpdateBasketAsync(basket);

			return basket;
		}
	}
}
