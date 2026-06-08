using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration.Utilities;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

internal class InstrumentedCache<TK, TV> : TimedMemoryCache<TK, TV>
{
	private class StatisticsLock
	{
	}

	internal CacheStatistics statistics = default(CacheStatistics);

	private readonly StatisticsLock mutex = new StatisticsLock();

	internal CacheStatistics Statistics
	{
		get
		{
			lock (mutex)
			{
				return statistics;
			}
		}
	}

	internal InstrumentedCache(int cacheSize)
		: base(cacheSize, long.MaxValue)
	{
	}

	internal InstrumentedCache(int cacheSize, long cacheLifetime)
		: base(cacheSize, cacheLifetime)
	{
	}

	internal InstrumentedCache(int cacheSize, long cacheLifetime, IEqualityComparer<TK> comparer)
		: base(cacheSize, cacheLifetime, comparer)
	{
	}

	public CacheEntry<TK, TV> Get2(TK key, long now)
	{
		CacheEntry<TK, TV> cacheEntry = Get(key, now);
		lock (mutex)
		{
			if (cacheEntry == null)
			{
				statistics.Misses++;
			}
			else
			{
				statistics.Hits++;
			}
		}
		return cacheEntry;
	}

	public void Update2(TK key, TV value, long loadTime, long now)
	{
		Update(key, value, now);
		lock (mutex)
		{
			statistics.Loads++;
			statistics.TotalLoadTime += loadTime;
		}
	}
}
