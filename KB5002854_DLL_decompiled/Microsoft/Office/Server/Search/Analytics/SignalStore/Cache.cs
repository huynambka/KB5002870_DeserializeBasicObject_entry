using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class Cache<TKey, TValue> : ICache<TKey, TValue>
{
	private readonly Dictionary<TKey, CacheItem<TValue>> data = new Dictionary<TKey, CacheItem<TValue>>();

	internal Func<DateTime> UtcNow { get; set; }

	public int NumberOfItems => data.Count;

	public Cache()
	{
		UtcNow = () => DateTime.UtcNow;
	}

	public TValue Lookup(TKey key, Func<TKey, TValue> addValueOnCacheMiss, bool invalidate = false, TimeSpan? timeToInvalidateLimit = null)
	{
		if (addValueOnCacheMiss == null)
		{
			throw new ArgumentException("addValueOnCacheMiss was null.");
		}
		TValue val = default(TValue);
		bool flag = data.ContainsKey(key);
		bool flag2 = false;
		if (flag && timeToInvalidateLimit.HasValue)
		{
			TimeSpan value = UtcNow() - data[key].LastAddValueTime;
			TimeSpan? timeSpan = timeToInvalidateLimit;
			flag2 = value > timeSpan;
		}
		bool flag3 = false;
		if (flag && !invalidate && !flag2)
		{
			val = data[key].Value;
		}
		else
		{
			try
			{
				val = addValueOnCacheMiss(key);
				flag3 = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5260829u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "Cache: failed to create value on cache miss (key: {0}, value: {1}): {2}", key, val, ex);
			}
		}
		if (flag3)
		{
			data[key] = new CacheItem<TValue>
			{
				Value = val,
				LastAddValueTime = UtcNow()
			};
		}
		return val;
	}
}
