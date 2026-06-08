using System;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.SharePoint.Taxonomy.Internal;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class CombinableCache<K, V> : ThreadSafeCache<K, V>, ICombinableCache
{
	internal const int OneMegaByte = 1048576;

	protected int estimatedCacheSize;

	protected TaxonomyCache taxonomyCache;

	public override int CacheSize => checked((int)Math.Round((float)estimatedCacheSize / 1048576f));

	public int CombinableCacheSize => CacheSize;

	private CombinableCache()
	{
	}

	internal CombinableCache(TaxonomyCache monitoringCache)
	{
		CommonUtilities.ConfirmNotNull(monitoringCache, "monitoringCache");
		taxonomyCache = monitoringCache;
		ULS.SendTraceTag(825516393u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Creating a cache and making it part of the Taxonomy caches.");
		taxonomyCache.Register(this);
	}

	protected override void AddedNotification(CacheEntry<K, V> entry)
	{
		if (entry != null && entry.Value != null)
		{
			taxonomyCache.MaintainCacheByUsage();
		}
		base.AddedNotification(entry);
	}

	public CountableEntry[] RemoveIfAlone(int sizeToRemove, double countSizeReductionAmount, ref int entryCount)
	{
		ULS.SendTraceTag(825516395u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Calculating cache entries to remove: start");
		int count = base.Count;
		CountableEntry[] array = new CountableEntry[count];
		if (count == 0)
		{
			ULS.SendTraceTag(825516396u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Nothing to remove from this cache.");
			return array;
		}
		CacheEntry<SharedItemInternalKey, SharedItemWrapper>[] array2 = new CacheEntry<SharedItemInternalKey, SharedItemWrapper>[count];
		using (AcquireReaderLock())
		{
			base.HashTable.Values.CopyTo(array2, 0);
		}
		Array.Sort(array2, new CacheEntry<SharedItemInternalKey, SharedItemWrapper>.SortByUsageCount());
		int num = 0;
		int num2 = 0;
		ULS.SendTraceTag(825516397u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Adjusting the cache entry count.");
		CacheEntry<SharedItemInternalKey, SharedItemWrapper>[] array3 = array2;
		checked
		{
			foreach (CacheEntry<SharedItemInternalKey, SharedItemWrapper> cacheEntry in array3)
			{
				cacheEntry.DecrementCount(countSizeReductionAmount);
				if (num < sizeToRemove)
				{
					SharedItemWrapper value = cacheEntry.Value;
					array[num2] = new CountableEntry(cacheEntry.Key, value.EstimatedSize, value.Type, cacheEntry.Count);
					num2++;
					num += value.EstimatedSize;
				}
			}
			ULS.SendTraceTag(825516398u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Adjusted the cache entry count.");
			entryCount = num2;
			ULS.SendTraceTag(825516399u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Calculating cache entries to remove: end");
			return array;
		}
	}
}
