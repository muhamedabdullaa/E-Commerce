using DomainLayer.Models.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
	public interface IOrderService
	{
		public Task<Order?> CreateOrderAsync(string buyerEmail, string basketId, int deliveryMethodId, Address shippingAddress);

		public Task<Order> GetOrderByIdForUserAsync(int orderId, string buyerEmail);
		public Task<IReadOnlyList<Order>> GetOrderForUserAsync(string buyerEmail);
	}
}
