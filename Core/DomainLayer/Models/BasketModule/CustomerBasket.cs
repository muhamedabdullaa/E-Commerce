	using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.BasketModule
{
	public class CustomerBasket
	{
		public CustomerBasket(string id, List<BasketItem> items)
		{
			Id = id;
			Items = new List<BasketItem>();
		}

		public string Id { get; set; }
		public List<BasketItem> Items { get; set; } = [];
		public string? PaymentIntentId { get; set; }
		public string? ClientSecret { get; set; }
		public int? DeliveryMethodId { get; set; }

	}
}
