using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
	static class SpecificationEvaluator
	{
		public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery ,ISpecification<TEntity,TKey> specifications) where TEntity:BaseEntity<TKey>
		{
			var Query = inputQuery;
			if(specifications.Criteria is not null)
			{
				Query = Query.Where(specifications.Criteria);	
			}
			if(specifications.OrderBy is not null)
			{
				Query = Query.OrderBy(specifications.OrderBy);
			}
			if (specifications.OrderByDesc is not null)
			{
				Query = Query.OrderByDescending(specifications.OrderByDesc);
			}
			if(specifications.IsPaginate && specifications.Skip > 0 && specifications.Take > 0)
			{
				Query = Query.Skip(specifications.Skip).Take(specifications.Take); 
			}
			if (specifications.IncludeExpressions is not null && specifications.IncludeExpressions.Count > 0)
			{
				foreach (var expression in specifications.IncludeExpressions)
					Query = Query.Include(expression);
			}
			return Query;
		}
	}
}
