using System;
using System.Collections.Concurrent;
using System.Runtime.Caching;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Library;

public static class PSMemoryCache
{
	private const string SentinelCacheEntryKey = "PJ:SentinelEntry";

	private const string DefaultCacheName = "DEFAULT";

	private static ConcurrentDictionary<string, MemoryCache> s_namedCaches = new ConcurrentDictionary<string, MemoryCache>(StringComparer.Ordinal);

	private static readonly CacheItemPolicy s_neverExpire = new CacheItemPolicy
	{
		AbsoluteExpiration = ObjectCache.InfiniteAbsoluteExpiration,
		SlidingExpiration = ObjectCache.NoSlidingExpiration
	};

	public static MemoryCache Default => GetNamedInstance("DEFAULT");

	public static MemoryCache GetNamedInstance(string cacheName)
	{
		MemoryCache value;
		while (true)
		{
			value = s_namedCaches.GetOrAdd(cacheName, (string name) => CreateNewMemoryCacheInstance(name));
			if (value.Contains("PJ:SentinelEntry"))
			{
				break;
			}
			if (s_namedCaches.TryRemove(cacheName, out value))
			{
				value.Dispose();
			}
		}
		return value;
	}

	public static void ClearNamedInstance(string cacheName)
	{
		if (!s_namedCaches.TryRemove(cacheName, out var value))
		{
			ULS.SendTraceTag(4216028u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Attempted to delete a non-existant named cache '{0}' at {1}", cacheName, Environment.StackTrace);
		}
		else
		{
			value.Dispose();
		}
	}

	private static MemoryCache CreateNewMemoryCacheInstance(string cacheName)
	{
		MemoryCache cache = new MemoryCache("PJ_" + cacheName + "_" + PSUtility.NewSequentialUid());
		AppDomain.CurrentDomain.DomainUnload += delegate
		{
			ULS.SendTraceTag(4216029u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Domain unloading, MemoryCache '{0}' will be cleared", cache.Name);
		};
		cache.Set("PJ:SentinelEntry", true, s_neverExpire);
		return cache;
	}
}
