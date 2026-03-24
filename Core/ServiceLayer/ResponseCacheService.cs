using ServiceAbstraction;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ServiceLayer
{
	public class ResponseCacheService : IResponseCacheService
	{
		private readonly IDatabase _database;
		public ResponseCacheService(IConnectionMultiplexer Redis)
		{
			_database = Redis.GetDatabase();
		}
		public async Task CachResponseAsync(string cachKey, object Response, TimeSpan ExpiresTime)
		{
			if (Response is null) return;
			var options = new JsonSerializerOptions()
			{
				PropertyNamingPolicy = JsonNamingPolicy.CamelCase
			};
			var SerializeResponse = JsonSerializer.Serialize(Response ,options);
			await _database.StringSetAsync(cachKey, SerializeResponse, ExpiresTime);

		}

		public async Task<string?> GetCachResponseAsync(string cachKey)
		{
			var cachResponse = await _database.StringGetAsync(cachKey);
			if (cachResponse.IsNullOrEmpty) return null;
			return cachResponse;
		}
	}
}
