using DomainLayer.Contracts;
using DomainLayer.Models;
using Persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly StoreDbContext dbContext;
		private readonly Dictionary<String, Object> Repositories = [];

		public UnitOfWork(StoreDbContext dbContext)
		{
			this.dbContext = dbContext;
		}
		public IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
		{
			var TypeName = typeof(TEntity).Name;
			if (Repositories.TryGetValue(TypeName, out object? valu))
				return (IGenericRepository<TEntity, Tkey>) valu;
			else
			{
				var Repo = new GenericRepository<TEntity, Tkey>(dbContext);
				Repositories["TypeName"] = Repo;
				return Repo;
			}

		}

		public async Task<int> SaveChangesAsync() => await dbContext.SaveChangesAsync();
		
	}
}
