using AutoMapper;
using DomainLayer.Contracts;
using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer
{
	public class ServiceManager(IUnitOfWork unitOfWork ,IBasketRepository basketRepository ,IMapper mapper ,IPayementService payementService) : IServiceManager
	{
		private readonly Lazy<IProductService> _LazyProductService = new Lazy<IProductService>( () => new ProductService(unitOfWork,mapper));
		public IProductService ProductService => _LazyProductService.Value;
		private readonly Lazy<IBasketService> _LazyBasketService = new Lazy<IBasketService>(() => new BasketService(basketRepository,mapper));
		public IBasketService BasketService => _LazyBasketService.Value;
		private readonly Lazy<IOrderService> _LazyOrderService = new Lazy<IOrderService>(() => new OrderService(basketRepository, unitOfWork,payementService));
		public IOrderService OrderService => _LazyOrderService.Value;

	}
}
