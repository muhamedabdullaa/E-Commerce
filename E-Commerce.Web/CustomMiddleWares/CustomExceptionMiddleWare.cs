using Shared.ErrorModels;
using System.Net;
using System.Text.Json;

namespace E_Commerce.Web.CustomMiddleWares
{
	public class CustomExceptionMiddleWare
	{
		private readonly RequestDelegate _next;
		private readonly ILogger logger;

		public CustomExceptionMiddleWare(RequestDelegate Next , ILogger<CustomExceptionMiddleWare> logger)
		{
			_next = Next;
			this.logger = logger;
		}
		public async Task InvokeAsync(HttpContext httpContext)
		{
			try
			{
				await _next.Invoke(httpContext);
			}
			catch (Exception ex)
			{

				logger.LogError(ex,"Something Went Wrong");
				//httpContext.Response.StatusCode = (int) HttpStatusCode.InternalServerError;
				httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

				httpContext.Response.ContentType = "application/json";

				var Respons = new ErrorToReturn()
				{
					StatusCode = StatusCodes.Status500InternalServerError,
					ErrorMessage = ex.Message,

				};
				//var ResponseToReturn = JsonSerializer.Serialize(Respons);
				//await httpContext.Response.WriteAsync(ResponseToReturn);
				await httpContext.Response.WriteAsJsonAsync(Respons);
			}

		}
	}
}
