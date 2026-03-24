using DomainLayer.Models.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
	public interface IPayementService
	{
		Task<CustomerBasket?> CreateOrUpdatePaymentIntent(string basketId); 
	}
}
