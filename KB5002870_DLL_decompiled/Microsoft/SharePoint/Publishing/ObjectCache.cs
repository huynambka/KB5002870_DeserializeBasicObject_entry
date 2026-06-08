using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class ObjectCache<K, V> : Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<K, V>
{
	private string name;

	protected int maximumCacheSize = 2000;

	protected double cacheSizeReductionAmount = 0.75;

	protected double countSizeReductionAmount = 0.25;

	protected double trimmingThreshold = 1.1;

	public string Name => name;

	public int MaximumCacheSize
	{
		get
		{
			using (AcquireReaderLock())
			{
				return maximumCacheSize;
			}
		}
		set
		{
			using (AcquireWriterLock())
			{
				if (value < 1)
				{
					value = 1;
				}
				maximumCacheSize = value;
			}
		}
	}

	public ObjectCache(string cacheName)
	{
		name = cacheName;
		perfHandle = ULS.PerfmonInstanceCreate(POID.CMSInstance_Obj, cacheName);
	}

	~ObjectCache()
	{
		ULS.PerfmonInstanceClose(perfHandle);
	}

	public override void UpdateGlobalVersion(long value)
	{
		base.UpdateGlobalVersion(value);
		if (value > globalVersionNumber && perfHandle > 0)
		{
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceCacheTotalFlushes_Count, 1L);
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceCacheFlush_Rate, 1L);
			ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceCache_Count, CacheSize);
		}
	}

	internal Stack<DictionaryEntry> GetCacheEntriesSortedByUsage()
	{
		CacheEntry<K, V>[] array = null;
		using (AcquireReaderLock())
		{
			array = new CacheEntry<K, V>[base.HashTable.Values.Count];
			base.HashTable.Values.CopyTo(array, 0);
		}
		Stack<DictionaryEntry> stack = new Stack<DictionaryEntry>(array.Length);
		Array.Sort(array, new CacheEntry<K, V>.SortByUsageCount());
		CacheEntry<K, V>[] array2 = array;
		foreach (CacheEntry<K, V> cacheEntry in array2)
		{
			cacheEntry.DecrementCount(countSizeReductionAmount);
			stack.Push(new DictionaryEntry(cacheEntry.Key, cacheEntry.Count));
		}
		return stack;
	}

	public void MaintainCacheByUsage()
	{
		if (maximumCacheSize <= 0 || !((double)CacheSize > (double)maximumCacheSize * trimmingThreshold))
		{
			return;
		}
		if (perfHandle > 0)
		{
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceCacheTotalCompacts_Count, 1L);
		}
		checked
		{
			using (AcquireWriterLock())
			{
				CacheEntry<K, V>[] array = new CacheEntry<K, V>[base.HashTable.Values.Count];
				base.HashTable.Values.CopyTo(array, 0);
				Array.Sort(array, new CacheEntry<K, V>.SortByUsageCount());
				CacheEntry<K, V>[] array2 = array;
				foreach (CacheEntry<K, V> cacheEntry in array2)
				{
					cacheEntry.DecrementCount(countSizeReductionAmount);
				}
				int num = (int)((double)maximumCacheSize * cacheSizeReductionAmount);
				if (num < 1)
				{
					num = 1;
				}
				int num2 = 0;
				for (int j = 0; j < array.Length; j++)
				{
					if (CacheSize <= num)
					{
						break;
					}
					CacheEntry<K, V> cacheEntry2 = array[j];
					RemoveKey(cacheEntry2.Key);
					num2++;
				}
				if (base.Count == 0 && CacheSize > 0)
				{
					ULS.SendTraceTag(6369743u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "While attempting to trim cache, removed all items but the estimated size is still: {0}, desired final size: {1}.", CacheSize.ToString(CultureInfo.InvariantCulture), num.ToString(CultureInfo.InvariantCulture));
					Flush();
				}
			}
			if (perfHandle > 0)
			{
				ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceCache_Count, CacheSize);
			}
		}
	}
}
