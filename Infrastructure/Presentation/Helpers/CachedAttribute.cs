using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Helpers
{
	public class CachedAttribute : Attribute, IAsyncActionFilter 
	{
		private readonly int expireTimeInSecond;

		public CachedAttribute(int ExpireTimeInSecond)
		{
			expireTimeInSecond = ExpireTimeInSecond;
		}
		public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
		{
			//Explicityly
			var CacheCervice = context.HttpContext.RequestServices.GetRequiredService<IResponseCacheService>();
			var CacheKey = GenerateCacheKeyFromRequest(context.HttpContext.Request);
			var CacheResponse = await CacheCervice.GetCachResponseAsync(CacheKey);

			if (!string.IsNullOrEmpty(CacheResponse))
			{
				var contentResult = new ContentResult()
				{
					Content = CacheResponse,
					ContentType = "application/json",
					StatusCode = 200,
				};
				context.Result = contentResult;
				return;
			}
			var executedEndPointContext = await next.Invoke();
			if (executedEndPointContext.Result is OkObjectResult result)
			{
				await CacheCervice.CachResponseAsync(CacheKey,result.Value,TimeSpan.FromSeconds(expireTimeInSecond));
			}
		}

		private string GenerateCacheKeyFromRequest(HttpRequest request)
		{
			var KeyBuilder = new StringBuilder();
			KeyBuilder.Append(request.Path);
			foreach(var (Key,Value) in request.Query.OrderBy(x => x.Key))
			{
				KeyBuilder.Append($"|{Key}-{Value}");
			}
			return KeyBuilder.ToString(); 
		}
	}
}
