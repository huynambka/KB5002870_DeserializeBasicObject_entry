using System;
using System.Web;
using System.Web.Caching;

namespace Microsoft.Office.Server.Search.Query;

internal class LocalSearchResultsCache : ISearchResultsCache
{
	private object cacheLock;

	private TimeSpan TTL;

	public bool IsValid => HttpRuntime.Cache != null;

	internal LocalSearchResultsCache(TimeSpan timeToLive)
	{
		cacheLock = new object();
		HttpRuntime.Cache.Add("", "", null, DateTime.MaxValue, timeToLive, CacheItemPriority.Normal, null);
		TTL = timeToLive;
	}

	public object Get(string key)
	{
		object result = null;
		if (HttpRuntime.Cache != null)
		{
			lock (cacheLock)
			{
				result = HttpRuntime.Cache[key];
			}
		}
		return result;
	}

	public void Put(string key, object value)
	{
		if (HttpRuntime.Cache != null)
		{
			lock (cacheLock)
			{
				HttpRuntime.Cache.Add(key, value, null, DateTime.MaxValue, TTL, CacheItemPriority.Normal, null);
			}
		}
	}
}
