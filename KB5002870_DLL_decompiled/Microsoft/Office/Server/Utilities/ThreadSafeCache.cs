using System;
using System.Collections;
using System.Reflection;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Utilities;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class ThreadSafeCache<K, V>
{
	protected class CacheEntry<CEK, CEV>
	{
		public class SortByUsageCount : IComparer
		{
			public int Compare(object obj1, object obj2)
			{
				CacheEntry<CEK, CEV> cacheEntry = obj1 as CacheEntry<CEK, CEV>;
				CacheEntry<CEK, CEV> cacheEntry2 = obj2 as CacheEntry<CEK, CEV>;
				int result = 0;
				if (cacheEntry != null && cacheEntry2 != null && cacheEntry.Count > cacheEntry2.Count)
				{
					result = 1;
				}
				else if (cacheEntry != null && cacheEntry2 != null && cacheEntry.Count < cacheEntry2.Count)
				{
					result = -1;
				}
				else if (cacheEntry != null && cacheEntry2 == null)
				{
					result = 1;
				}
				else if (cacheEntry == null && cacheEntry2 != null)
				{
					result = -1;
				}
				return result;
			}
		}

		private const double DefaultReductionAmount = 0.25;

		private CEV cacheValue = default(CEV);

		private CEK key = default(CEK);

		private int count;

		public CEV Value => cacheValue;

		public CEK Key => key;

		public int Count
		{
			get
			{
				return count;
			}
			set
			{
				count = value;
			}
		}

		public CacheEntry(CEK key, CEV value)
		{
			cacheValue = value;
			this.key = key;
		}

		public void IncrementCount()
		{
			checked
			{
				if (count < int.MaxValue)
				{
					count++;
				}
			}
		}

		public void DecrementCount(double reductionAmount)
		{
			if (!(reductionAmount > 0.0) || !(reductionAmount < 1.0))
			{
				reductionAmount = 0.25;
			}
			count = checked((int)((double)count * reductionAmount));
		}

		public override int GetHashCode()
		{
			return key.GetHashCode();
		}
	}

	private ISPReaderWriterLock cacheLock = SPReaderWriterLock.Create("ThreadSafeCache", ULSCat.msoulscat_CMS_Caching, -1, LockRecursionPolicy.SupportsRecursion);

	private Hashtable unsynccache = new Hashtable();

	private Hashtable cache;

	protected long globalVersionNumber;

	protected Hashtable HashTable => cache;

	public virtual int CacheSize => HashTable.Count;

	public virtual V this[K key]
	{
		get
		{
			V result = default(V);
			bool hit = false;
			using (AcquireReaderLock())
			{
				if (cache[key] is CacheEntry<K, V> cacheEntry)
				{
					cacheEntry.IncrementCount();
					result = cacheEntry.Value;
					hit = true;
				}
			}
			UpdatePerfCounterForRead(hit);
			return result;
		}
		set
		{
			bool flag = false;
			using (AcquireWriterLock())
			{
				CacheEntry<K, V> cacheEntry = new CacheEntry<K, V>(key, value);
				if (cache[key] is CacheEntry<K, V> cacheEntry2)
				{
					cacheEntry.Count = cacheEntry2.Count;
					TrimmingNotification(cacheEntry2);
				}
				else
				{
					flag = true;
				}
				cacheEntry.IncrementCount();
				cache[key] = cacheEntry;
				AddedNotification(cacheEntry);
			}
			if (flag)
			{
				UpdatePerfCounterForNewEntry();
			}
		}
	}

	public ICollection Keys => cache.Keys;

	public int Count => cache.Count;

	public ThreadSafeCache()
	{
		cache = unsynccache;
	}

	protected IDisposable AcquireReaderLock()
	{
		return cacheLock.AcquireReaderLock();
	}

	protected IDisposable AcquireWriterLock()
	{
		return cacheLock.AcquireWriterLock();
	}

	public virtual bool TryGetValue(K key, out V value)
	{
		bool flag = false;
		value = default(V);
		bool hit = false;
		using (AcquireReaderLock())
		{
			CacheEntry<K, V> cacheEntry = cache[key] as CacheEntry<K, V>;
			flag = cacheEntry != null;
			if (flag)
			{
				cacheEntry.IncrementCount();
				value = cacheEntry.Value;
				hit = true;
			}
		}
		UpdatePerfCounterForRead(hit);
		return flag;
	}

	public virtual void RemoveKey(K key)
	{
		bool flag = false;
		using (AcquireWriterLock())
		{
			if (cache[key] is CacheEntry<K, V> entry)
			{
				TrimmingNotification(entry);
				cache.Remove(key);
				flag = true;
			}
		}
		if (flag)
		{
			UpdatePerfCounterForRemovedEntry();
		}
	}

	public virtual void UpdateGlobalVersion(long value)
	{
		if (value > globalVersionNumber)
		{
			using (AcquireWriterLock())
			{
				Flush();
				globalVersionNumber = value;
			}
		}
	}

	public virtual void Flush()
	{
		int count = cache.Count;
		using (AcquireWriterLock())
		{
			cache.Clear();
		}
		UpdatePerfCounterForFlush(count);
	}

	public virtual bool ContainsKey(K key)
	{
		using (AcquireReaderLock())
		{
			return cache.ContainsKey(key);
		}
	}

	protected virtual void AddedNotification(CacheEntry<K, V> entry)
	{
	}

	protected virtual void TrimmingNotification(CacheEntry<K, V> entry)
	{
	}

	protected virtual void UpdatePerfCounterForRead(bool hit)
	{
	}

	protected virtual void UpdatePerfCounterForNewEntry()
	{
	}

	protected virtual void UpdatePerfCounterForRemovedEntry()
	{
	}

	protected virtual void UpdatePerfCounterForFlush(int previousSize)
	{
	}
}
