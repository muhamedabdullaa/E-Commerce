using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.BasketDtos
{
	public class BasketDto
	{
		public string Id { get; set; }
		public List<BasketItemDto> Items { get; set; } = [];
		public string? PaymentIntentId { get; set; }
		public string? ClientSecret { get; set; }
		public int? DeliveryMethodId { get; set; }
	}
}
