using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
	public interface IResponseCacheService
	{
		//Cache Data
		public Task CachResponseAsync(string cachKey,object Response , TimeSpan ExpiresTime);
		//Get Cached Data
		public Task<string?> GetCachResponseAsync(string cachKey);
	}
}
