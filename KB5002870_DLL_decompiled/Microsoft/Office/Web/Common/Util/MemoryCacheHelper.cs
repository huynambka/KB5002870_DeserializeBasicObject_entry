using System;
using System.Runtime.Caching;

namespace Microsoft.Office.Web.Common.Util;

public static class MemoryCacheHelper
{
	public static T GetOrSetCachedData<T>(string cacheKey, object cacheLock, int expirationTimeInMinutes, Func<T> getDataCallback) where T : class
	{
		if (MemoryCache.Default.Get(cacheKey) is T result)
		{
			return result;
		}
		lock (cacheLock)
		{
			if (MemoryCache.Default.Get(cacheKey) is T result2)
			{
				return result2;
			}
			T val = ((getDataCallback != null) ? getDataCallback() : null);
			if (val != null)
			{
				CacheItemPolicy policy = new CacheItemPolicy
				{
					AbsoluteExpiration = new DateTimeOffset(DateTime.Now.AddMinutes(expirationTimeInMinutes))
				};
				MemoryCache.Default.Set(cacheKey, val, policy);
			}
			return val;
		}
	}
}
