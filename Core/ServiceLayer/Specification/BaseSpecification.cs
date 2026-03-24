using DomainLayer.Contracts;
using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.Specification
{
	public abstract class BaseSpecification<TEntity, Tkey> : ISpecification<TEntity, Tkey> where TEntity : BaseEntity<Tkey>
	{
		protected BaseSpecification(Expression<Func<TEntity, bool>>? CriteriaExpression)
		{
			Criteria = CriteriaExpression;
		}
		public Expression<Func<TEntity, bool>>? Criteria { get; private set; }

		#region Includes
		public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];

	

		public void AddIncludes(Expression<Func<TEntity, object>> include)
		{
			IncludeExpressions.Add(include);
		}
		#endregion
		#region Sorting
		public Expression<Func<TEntity, object>> OrderBy { get; private set; }

		public Expression<Func<TEntity, object>> OrderByDesc { get; private set; }
		
		protected void AddOrderBy(Expression<Func<TEntity, object>> orderExp)
		{
			OrderBy = orderExp;
		}
		protected void AddOrderByDesc(Expression<Func<TEntity, object>> orderExp)
		{
			OrderByDesc = orderExp;
		}
		#endregion
		#region Pagination
		public int Skip { get ; private set ; }
		public int Take { get ; private set ; }
		public bool IsPaginate { get ; set ; }
		protected void ApplyPagination(int pageSize , int pageIndex)
		{
			IsPaginate = true;
			Take = pageSize;
			Skip = (pageIndex - 1) * pageSize;
		}

		#endregion
	}
}
