using System;
using System.Globalization;
using System.Threading;
using System.Web.Caching;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Utility;

internal static class PJCache
{
	private class CacheItem<T>
	{
		public string Key { get; set; }

		public T Value { get; set; }

		public CacheDependency CacheDependency { get; set; }

		public PJCachePolicy Policy { get; set; }

		public DateTime StartTime { get; set; }

		public CacheItem(string key, T value, CacheDependency cacheDependency, PJCachePolicy policy)
		{
			Key = key;
			Value = value;
			CacheDependency = cacheDependency;
			Policy = policy;
		}
	}

	private static Func<IPJCache> CacheProivder = () => PJHttpCache.GetInstance();

	private static TimeSpan AcceptableTimeDelta = new TimeSpan(0, 0, 0, 2);

	public static bool TryGetObject<T>(string key, ref T value)
	{
		bool found;
		T val = InternalGetCachedObject<T>(key, shouldThrowIfNotFound: false, out found);
		if (found)
		{
			value = val;
		}
		return found;
	}

	public static T GetObject<T>(string key)
	{
		bool found;
		return InternalGetCachedObject<T>(key, shouldThrowIfNotFound: true, out found);
	}

	public static bool AddObject<T>(string key, T value)
	{
		return AddObject(key, value, throwIfAlreadyPresent: false, null);
	}

	public static bool AddObject<T>(string key, T value, bool throwIfAlreadyPresent)
	{
		return InternalAddObject(key, value, throwIfAlreadyPresent, null, null);
	}

	public static bool AddObject<T>(string key, T value, bool throwIfAlreadyPresent, PJCachePolicy policy)
	{
		return InternalAddObject(key, value, throwIfAlreadyPresent, policy, null);
	}

	public static bool AddObject<T>(string key, T value, bool throwIfAlreadyPresent, PJCachePolicy policy, CacheDependency cacheDependency)
	{
		return InternalAddObject(key, value, throwIfAlreadyPresent, policy, cacheDependency);
	}

	public static void RemoveObject(string key)
	{
		if (!string.IsNullOrEmpty(key) && TryGetCache(out var cache))
		{
			cache.Remove(key);
		}
	}

	public static void Clear()
	{
		if (TryGetCache(out var cache))
		{
			cache.Clear();
		}
	}

	private static bool InternalAddObject<T>(string key, T value, bool throwIfAlreadyPresent, PJCachePolicy policy, CacheDependency cacheDependency)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		if (!TryGetCache(out var cache))
		{
			return false;
		}
		if (InternalItemExistsInCache(key) && throwIfAlreadyPresent)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Object with key '{0}' already exists in cache.", new object[1] { key }), "key");
		}
		if (policy == null)
		{
			policy = PJCachePolicy.GetDefaultPolicy();
		}
		CacheItem<T> cacheItem = new CacheItem<T>(key, value, cacheDependency, policy);
		cacheItem.StartTime = DateTime.UtcNow;
		ULS.SendTraceTag(299717u, ULSCat.msoulscat_PS_ServerCache, ULSTraceLevel.Verbose, GenerateLogCacheUsageText(key, "CACHE ADD"));
		cache.Insert(cacheItem.Key, cacheItem, cacheItem.CacheDependency, cacheItem.Policy.AbsoluteExpiration, cacheItem.Policy.SlidingExpiration, CacheItemPriority.Normal, RemoveCallback<T>);
		return true;
	}

	private static T InternalGetCachedObject<T>(string key, bool shouldThrowIfNotFound, out bool found)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		found = false;
		if (!TryGetCache(out var cache))
		{
			return default(T);
		}
		object obj = cache[key];
		if (obj == null)
		{
			if (shouldThrowIfNotFound)
			{
				throw new ArgumentException(key);
			}
			ULS.SendTraceTag(299718u, ULSCat.msoulscat_PS_ServerCache, ULSTraceLevel.Verbose, GenerateLogCacheUsageText(key, "CACHE MISS"));
			found = false;
			return default(T);
		}
		if (!(obj is CacheItem<T> cacheItem))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Invalid type for cache object with key '{0}'.", new object[1] { key }));
		}
		ULS.SendTraceTag(299719u, ULSCat.msoulscat_PS_ServerCache, ULSTraceLevel.Verbose, GenerateLogCacheUsageText(key, "CACHE GET"));
		found = true;
		return cacheItem.Value;
	}

	private static bool InternalItemExistsInCache(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		if (!TryGetCache(out var cache))
		{
			return false;
		}
		return cache[key] != null;
	}

	private static void RemoveCallback<T>(string key, object value, CacheItemRemovedReason reason)
	{
		if (!(value is CacheItem<T> cacheItem))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Invalid type for cache object with key '{0}'.", new object[1] { key }));
		}
		ExamineCacheExpiration(key, cacheItem, reason);
		if (cacheItem.Value is IDisposable disposable)
		{
			disposable.Dispose();
		}
	}

	private static bool TryGetCache(out IPJCache cache)
	{
		cache = CacheProivder();
		return cache != null;
	}

	internal static void SetCacheProvider(Func<IPJCache> provider)
	{
		Interlocked.Exchange(ref CacheProivder, provider);
	}

	private static void ExamineCacheExpiration<T>(string key, CacheItem<T> cacheItem, CacheItemRemovedReason reason)
	{
		DateTime utcNow = DateTime.UtcNow;
		TimeSpan timeSpan = utcNow.Subtract(cacheItem.StartTime);
		TimeSpan timeSpan2;
		string expirationTypeText;
		if (cacheItem.Policy.SlidingExpiration != Cache.NoSlidingExpiration)
		{
			timeSpan2 = cacheItem.Policy.SlidingExpiration.Subtract(timeSpan);
			expirationTypeText = string.Format(CultureInfo.InvariantCulture, "Sliding, {0}", new object[1] { cacheItem.Policy.SlidingExpiration });
		}
		else
		{
			timeSpan2 = cacheItem.Policy.AbsoluteExpiration.Subtract(utcNow);
			expirationTypeText = string.Format(CultureInfo.InvariantCulture, "Absolute, {0}", new object[1] { cacheItem.Policy.AbsoluteExpiration });
		}
		string anotherExpirationReason = "EXPECTED REMOVAL";
		if ((reason == CacheItemRemovedReason.DependencyChanged || reason == CacheItemRemovedReason.Expired) && timeSpan2 > AcceptableTimeDelta)
		{
			anotherExpirationReason = "EARLY REMOVAL";
		}
		ULS.SendTraceTag(299720u, ULSCat.msoulscat_PS_ServerCache, ULSTraceLevel.Verbose, GenerateLogCacheExpirationText(key, timeSpan, reason, anotherExpirationReason, cacheItem.StartTime, utcNow, expirationTypeText));
	}

	private static string GenerateLogCacheExpirationText(string key, TimeSpan lifeSpan, CacheItemRemovedReason reason, string anotherExpirationReason, DateTime startTime, DateTime endTime, string expirationTypeText)
	{
		return string.Format(CultureInfo.InvariantCulture, "PSCACHEEXPIRATION || {0} || {1} || {2} || {3} || StartTime: {4} || EndTime: {5} || Expiration: {6}.", key, (int)lifeSpan.TotalMilliseconds, reason, anotherExpirationReason, startTime, endTime, expirationTypeText);
	}

	private static string GenerateLogCacheUsageText(string key, string usage)
	{
		return string.Format(CultureInfo.InvariantCulture, "PSCACHEUSAGE || {0} || {1} || {2}.", new object[3]
		{
			key,
			usage,
			DateTime.UtcNow
		});
	}
}
