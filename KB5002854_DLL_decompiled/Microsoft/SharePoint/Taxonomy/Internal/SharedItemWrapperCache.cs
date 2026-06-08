using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SharedItemWrapperCache : CombinableCache<SharedItemInternalKey, SharedItemWrapper>
{
	private ItemType itemType;

	private Dictionary<SharedItemKey, SharedItemWrapper> lookupBySharedItemKey;

	public override SharedItemWrapper this[SharedItemInternalKey key]
	{
		get
		{
			return base[key];
		}
		set
		{
			Add(value, forceAdd: false);
		}
	}

	internal ItemType ItemType => itemType;

	internal SharedItemWrapperCache(ItemType itemType, TaxonomyCache taxonomyCache)
		: base(taxonomyCache)
	{
		CommonUtilities.ConfirmNotNull(taxonomyCache, "taxonomyCache");
		ULS.SendTraceTag(7356832u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Creating a Taxonomy {0} cache", itemType.ToString());
		this.itemType = itemType;
		lookupBySharedItemKey = new Dictionary<SharedItemKey, SharedItemWrapper>();
	}

	public override void Flush()
	{
		using (AcquireWriterLock())
		{
			ULS.SendTraceTag(7356833u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Flushing the Taxonomy {0} cache", itemType.ToString());
			base.Flush();
			lookupBySharedItemKey.Clear();
			estimatedCacheSize = 0;
		}
	}

	public override void RemoveKey(SharedItemInternalKey key)
	{
		using (AcquireWriterLock())
		{
			SharedItemWrapper sharedItemWrapper = base[key];
			if (sharedItemWrapper != null)
			{
				base.RemoveKey(key);
				if (!lookupBySharedItemKey.Remove(sharedItemWrapper.Item.SharedItemKey))
				{
					ULS.SendTraceTag(7356834u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Taxonomy shared cache has inconsistent guids and ids.");
				}
			}
		}
	}

	protected override void TrimmingNotification(CacheEntry<SharedItemInternalKey, SharedItemWrapper> entry)
	{
		checked
		{
			if (entry != null && entry.Value != null)
			{
				ULS.SendTraceTag(7356835u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Trimming the cache size when a cache entry is removed");
				estimatedCacheSize -= entry.Value.EstimatedSize;
				estimatedCacheSize -= 35;
				estimatedCacheSize -= 8;
				estimatedCacheSize -= 16;
				estimatedCacheSize -= 30;
			}
			base.TrimmingNotification(entry);
		}
	}

	protected override void AddedNotification(CacheEntry<SharedItemInternalKey, SharedItemWrapper> entry)
	{
		if (entry != null && entry.Value != null)
		{
			ULS.SendTraceTag(7356864u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Increasing the cache size when a cache entry is added.");
			SharedItemWrapper value = entry.Value;
			AdjustEstimatedCacheSize(35);
			AdjustEstimatedCacheSize(value.EstimatedSize);
			AdjustEstimatedCacheSize(8);
			AdjustEstimatedCacheSize(16);
			AdjustEstimatedCacheSize(30);
		}
		base.AddedNotification(entry);
	}

	internal void Flush(Guid partitionId)
	{
		using (AcquireWriterLock())
		{
			ULS.SendTraceTag(7356865u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Flushing the partition {0} in the Taxonomy {1} cache", partitionId.ToString(), itemType.ToString());
			List<CacheEntry<SharedItemInternalKey, SharedItemWrapper>> list = new List<CacheEntry<SharedItemInternalKey, SharedItemWrapper>>();
			foreach (CacheEntry<SharedItemInternalKey, SharedItemWrapper> value in base.HashTable.Values)
			{
				if (value != null && value.Value != null && value.Value.Item.PartitionId == partitionId)
				{
					list.Add(value);
				}
			}
			foreach (CacheEntry<SharedItemInternalKey, SharedItemWrapper> item in list)
			{
				base.HashTable.Remove(item.Key);
				lookupBySharedItemKey.Remove(item.Value.Item.SharedItemKey);
				TrimmingNotification(item);
			}
		}
	}

	internal void Add(SharedItemWrapper value, bool forceAdd)
	{
		CommonUtilities.ConfirmNotNull(value, "value");
		bool flag = true;
		SharedItemWrapper sharedItemWrapper = base[value.Item.SharedItemInternalKey];
		if (sharedItemWrapper != null)
		{
			DateTime lastModifiedTime = sharedItemWrapper.Item.LastModifiedTime;
			DateTime lastModifiedTime2 = value.Item.LastModifiedTime;
			flag = lastModifiedTime < lastModifiedTime2 || (lastModifiedTime == lastModifiedTime2 && forceAdd);
		}
		if (flag)
		{
			using (AcquireWriterLock())
			{
				lookupBySharedItemKey[value.Item.SharedItemKey] = value;
				base[value.Item.SharedItemInternalKey] = value;
				value.Item.InCache = true;
				ULS.SendTraceTag(7356867u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "An object has been added to the cache.");
			}
		}
	}

	internal void RemoveAllCachedTermsInTermSet(SharedItemInternalKey termSetId, DateTime changeTime)
	{
		ULS.SendTraceTag(7356868u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Finding  all cached Terms of a TermSet");
		if (itemType != ItemType.Term)
		{
			return;
		}
		List<int> list = new List<int>();
		using (AcquireReaderLock())
		{
			SharedTerm sharedTerm = null;
			SharedItemWrapper sharedItemWrapper = null;
			foreach (SharedItemInternalKey key in base.HashTable.Keys)
			{
				sharedItemWrapper = this[key];
				if (sharedItemWrapper != null)
				{
					sharedTerm = (SharedTerm)sharedItemWrapper.Item;
					if (sharedTerm != null && sharedTerm.PartitionId == termSetId.PartitionId && sharedTerm.Memberships.ContainsKey(termSetId.InternalId))
					{
						list.Add(sharedTerm.Id);
					}
				}
			}
		}
		ULS.SendTraceTag(7356870u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Removing all cached Terms of a TermSet");
		RemoveCachedItems(termSetId.PartitionId, list, changeTime);
	}

	internal void RemoveCachedItems(Guid partitionId, List<int> idList, DateTime changeTime)
	{
		if (idList.Count == 0)
		{
			return;
		}
		ULS.SendTraceTag(7356872u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Removing a list of cached objects");
		using (AcquireWriterLock())
		{
			foreach (int id in idList)
			{
				SharedItemInternalKey key = new SharedItemInternalKey(partitionId, id);
				SharedItemWrapper sharedItemWrapper = base[key];
				if (sharedItemWrapper != null && sharedItemWrapper.Item.LastModifiedTime < changeTime)
				{
					base.RemoveKey(key);
					lookupBySharedItemKey.Remove(sharedItemWrapper.Item.SharedItemKey);
				}
			}
		}
		ULS.SendTraceTag(7356873u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Removed a list of cached objects");
	}

	internal List<SharedItemKey> GetAllKeys()
	{
		using (AcquireReaderLock())
		{
			List<SharedItemKey> list = new List<SharedItemKey>(base.HashTable.Count);
			SharedItemWrapper sharedItemWrapper = null;
			foreach (SharedItemInternalKey key in base.HashTable.Keys)
			{
				sharedItemWrapper = this[key];
				if (sharedItemWrapper != null)
				{
					list.Add(sharedItemWrapper.Item.SharedItemKey);
				}
			}
			return list;
		}
	}

	internal SharedItemWrapper GetItem(Guid partitionId, Guid uniqueId)
	{
		SharedItemWrapper value = null;
		using (AcquireReaderLock())
		{
			SharedItemKey key = new SharedItemKey(partitionId, uniqueId);
			if (!lookupBySharedItemKey.TryGetValue(key, out value))
			{
				return null;
			}
			return value;
		}
	}

	private void AdjustEstimatedCacheSize(int change)
	{
		checked
		{
			estimatedCacheSize += change;
		}
	}
}
