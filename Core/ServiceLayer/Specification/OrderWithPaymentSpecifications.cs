using DomainLayer.Models.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.Specification
{
	public class OrderWithPaymentSpecifications : BaseSpecification<Order,int>
	{
		public OrderWithPaymentSpecifications(string paymentIntentId) : base(o => o.PaymentIntentId == paymentIntentId)
		{
			
		}
	}
}
