using DomainLayer.Contracts;
using DomainLayer.Models.BasketModule;
using DomainLayer.Models.OrderModule;
using DomainLayer.Models.ProductModule;
using ServiceAbstraction;
using ServiceLayer.Specification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer
{
	public class OrderService : IOrderService
	{
		private readonly IBasketRepository _basketRepository;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IPayementService payementService;

		public OrderService(IBasketRepository basketRepository , IUnitOfWork unitOfWork , IPayementService payementService)
		{
			_basketRepository = basketRepository;
			_unitOfWork = unitOfWork;
			this.payementService = payementService;
		}

		public async Task<Order?> CreateOrderAsync(string buyerEmail, string basketId, int deliveryMethodId, Address shippingAddress )
		{
			// 1. Get Basket From Basket Repo 
			var basket = await _basketRepository.GetBasketAsync(basketId);

			// 2. Get Selected item From Product Repo
			var orderItems = new List<OrderItem>();
			if(basket?.Items?.Count > 0)
			{
				foreach(var item in basket.Items)
				{
					var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(item.Id);
					var productItemOrder = new ProductItemOrdered(item.Id,product.Name,product.PictureUrl);
					var orderItem = new OrderItem(productItemOrder,item.Price,item.Quantity);
					orderItems.Add(orderItem);
				}
			}

			// 3. Calculate SubTotal
			var subTotal = orderItems.Sum(o => o.Price * o.Quantity);
			// 4. Get Delivery Method From DeliveryMethod Repo
			var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(deliveryMethodId);
			// 5. Create Order
			var spec = new OrderWithPaymentSpecifications(basket.PaymentIntentId );
			var exOrder = await _unitOfWork.GetRepository<Order,int>().GetByIdAsync(spec);
			if (exOrder is not null)
			{
				_unitOfWork.GetRepository<Order, int>().Remove(exOrder);
				await payementService.CreateOrUpdatePaymentIntent(basketId);

			}
			var order = new Order(buyerEmail,shippingAddress,deliveryMethod,orderItems,subTotal ,basket.PaymentIntentId);
			await _unitOfWork.GetRepository<Order,int>().Add(order);
			// 6. Save To Database
			 var Result = await _unitOfWork.SaveChangesAsync();
			if (Result <= 0) return null!;
			return order;
		}

		public Task<Order> GetOrderByIdForUserAsync(int orderId, string buyerEmail)
		{
			throw new NotImplementedException();
		}

		public Task<IReadOnlyList<Order>> GetOrderForUserAsync(string buyerEmail)
		{
			throw new NotImplementedException();
		}
	}
}
