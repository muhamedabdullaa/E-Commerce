using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
	public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
	{
		private readonly StoreDbContext dbContext;

		public GenericRepository(StoreDbContext dbContext)
		{
			this.dbContext = dbContext;
		}
		public async Task Add(TEntity entity) => await dbContext.Set<TEntity>().AddAsync(entity);


		public async Task<IEnumerable<TEntity>> GetAllAsync() => await dbContext.Set<TEntity>().ToListAsync();

		public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification)
		{
			return await SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), specification).ToListAsync();

		}

		public async Task<TEntity?> GetByIdAsync(TKey id) => await dbContext.Set<TEntity>().FindAsync(id);

		public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> specification)
		{
			return await SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), specification).FirstOrDefaultAsync();
		}

		public void Remove(TEntity entity) =>  dbContext.Set<TEntity>().Remove(entity);


		public void Update(TEntity entity) =>  dbContext.Set<TEntity>().Update(entity);


	}
}
