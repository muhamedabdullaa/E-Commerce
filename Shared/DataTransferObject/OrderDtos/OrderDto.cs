using DomainLayer.Models.OrderModule;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.OrderDtos
{
	public class OrderDto
	{
		[Required]
		public string BuyerEmail { get; set; }
		[Required]
		public string BasketId { get; set; }
		[Required]
		public int DeliveryMethodId { get; set; }
		public OrderAddressDto ShippingAddress { get; set; }

	}
}
