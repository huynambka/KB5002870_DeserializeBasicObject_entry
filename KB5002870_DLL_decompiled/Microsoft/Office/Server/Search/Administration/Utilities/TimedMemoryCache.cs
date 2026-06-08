using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration.Utilities;

internal class TimedMemoryCache<KeyT, ValueT>
{
	private class CacheLock
	{
	}

	private readonly CacheEntry<KeyT, ValueT>[] entries;

	private readonly IDictionary<KeyT, int> dictionary;

	private readonly IEqualityComparer<KeyT> comparer;

	private readonly long cacheLifetime;

	private int clockHand;

	private readonly CacheLock mutex = new CacheLock();

	internal TimedMemoryCache(int cacheSize, long cacheLifetime)
	{
		entries = new CacheEntry<KeyT, ValueT>[cacheSize];
		dictionary = new Dictionary<KeyT, int>(cacheSize);
		comparer = null;
		this.cacheLifetime = cacheLifetime;
		clockHand = 0;
	}

	internal TimedMemoryCache(int cacheSize, long cacheLifetime, IEqualityComparer<KeyT> comparer)
	{
		entries = new CacheEntry<KeyT, ValueT>[cacheSize];
		dictionary = new Dictionary<KeyT, int>(cacheSize, comparer);
		this.comparer = comparer;
		this.cacheLifetime = cacheLifetime;
		clockHand = 0;
	}

	private void RemoveFromCache(KeyT key, CacheEntry<KeyT, ValueT> entry)
	{
		dictionary.Remove(key);
		entry.Used = false;
		entry.Free = true;
		entry.Value = default(ValueT);
		entry.Key = default(KeyT);
	}

	internal CacheEntry<KeyT, ValueT> Get(KeyT key, long now)
	{
		lock (mutex)
		{
			if (dictionary.TryGetValue(key, out var value))
			{
				CacheEntry<KeyT, ValueT> cacheEntry = entries[value];
				if (!((comparer != null) ? comparer.Equals(key, cacheEntry.Key) : key.Equals(cacheEntry.Key)))
				{
					ULS.SendTraceTag(17106510u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "A key/value mismatch was found for key '{0}'. Removing it from cache.", key);
					CacheEntry<KeyT, ValueT> cacheEntry2 = Get(cacheEntry.Key, now);
					if (cacheEntry2 != null && object.ReferenceEquals(cacheEntry2, cacheEntry))
					{
						dictionary.Remove(key);
					}
					else
					{
						RemoveFromCache(key, cacheEntry);
					}
					return null;
				}
				if (now - cacheEntry.Created < cacheLifetime)
				{
					cacheEntry.Used = true;
					return cacheEntry;
				}
				RemoveFromCache(key, cacheEntry);
			}
			return null;
		}
	}

	internal CacheEntry<KeyT, ValueT> Update(KeyT key, ValueT value, long now)
	{
		lock (mutex)
		{
			CacheEntry<KeyT, ValueT> cacheEntry;
			if (dictionary.TryGetValue(key, out var value2))
			{
				cacheEntry = entries[value2];
			}
			else
			{
				cacheEntry = null;
				while (cacheEntry == null)
				{
					CacheEntry<KeyT, ValueT> cacheEntry2 = entries[clockHand];
					if (cacheEntry2 == null)
					{
						cacheEntry = new CacheEntry<KeyT, ValueT>();
						dictionary[key] = clockHand;
						entries[clockHand] = cacheEntry;
					}
					else if (cacheEntry2.Used && now - cacheEntry2.Created < cacheLifetime)
					{
						cacheEntry2.Used = false;
					}
					else
					{
						cacheEntry = cacheEntry2;
						if (!cacheEntry.Free)
						{
							dictionary.Remove(cacheEntry2.Key);
						}
						dictionary[key] = clockHand;
					}
					clockHand++;
					if (clockHand >= entries.Length)
					{
						clockHand = 0;
					}
				}
			}
			cacheEntry.Key = key;
			cacheEntry.Used = true;
			cacheEntry.Free = false;
			cacheEntry.Created = now;
			cacheEntry.Value = value;
			return cacheEntry;
		}
	}
}
