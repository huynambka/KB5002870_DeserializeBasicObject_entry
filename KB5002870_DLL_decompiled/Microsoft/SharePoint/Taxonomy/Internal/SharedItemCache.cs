using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal abstract class SharedItemCache
{
	private readonly SharedItemWrapperCache sharedItemWrapperCache;

	protected SharedItemWrapperCache SharedItemWrapperCache => sharedItemWrapperCache;

	internal SharedItemCache(ItemType itemType, TaxonomyCache taxonomyCache)
	{
		sharedItemWrapperCache = new SharedItemWrapperCache(itemType, taxonomyCache);
	}

	internal void Flush()
	{
		sharedItemWrapperCache.Flush();
	}

	internal void Flush(Guid partitionId)
	{
		sharedItemWrapperCache.Flush(partitionId);
	}

	internal void RemoveKey(SharedItemInternalKey internalKey)
	{
		sharedItemWrapperCache.RemoveKey(internalKey);
	}

	internal void Add(SharedGroup sharedGroup, bool forceAdd)
	{
		sharedItemWrapperCache.Add(new SharedItemWrapper(sharedGroup), forceAdd);
	}

	internal void Add(SharedTermSet sharedTermSet, bool forceAdd)
	{
		sharedItemWrapperCache.Add(new SharedItemWrapper(sharedTermSet), forceAdd);
	}

	internal void Add(SharedTerm sharedTerm, bool forceAdd)
	{
		sharedItemWrapperCache.Add(new SharedItemWrapper(sharedTerm), forceAdd);
	}

	internal T GetItemFromSandboxOrCache<T>(TermStore termStore, Guid itemUniqueId) where T : SharedItem
	{
		T val = null;
		SandboxItem sandBoxItem = null;
		if (termStore.Sandbox.TryGetItem(itemUniqueId, sharedItemWrapperCache.ItemType, out sandBoxItem))
		{
			val = (T)sandBoxItem.SharedItem;
		}
		if (val == null)
		{
			val = (T)GetSharedItem(termStore.PartitionId, itemUniqueId);
		}
		return val;
	}

	internal T GetItemFromSandboxOrCache<T>(TermStore termStore, int itemId) where T : SharedItem
	{
		T val = null;
		SandboxItem sandboxItem = null;
		sandboxItem = termStore.Sandbox.GetItem(itemId, sharedItemWrapperCache.ItemType);
		if (sandboxItem != null)
		{
			return (T)sandboxItem.SharedItem;
		}
		return (T)GetSharedItem(termStore.PartitionId, itemId);
	}

	internal void GetItems<T>(List<T> itemList, TermStore termStore, ICollection<int> inputIdList, out List<int> missingIdList) where T : SharedItem
	{
		CommonUtilities.ConfirmNotNull(itemList, "itemList");
		CommonUtilities.ConfirmNotNull(inputIdList, "inputIdList");
		ULS.SendTraceTag(825516596u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Retrieving a list of objects");
		missingIdList = new List<int>();
		foreach (int inputId in inputIdList)
		{
			T itemFromSandboxOrCache = GetItemFromSandboxOrCache<T>(termStore, inputId);
			if (itemFromSandboxOrCache != null)
			{
				itemList.Add(itemFromSandboxOrCache);
			}
			else
			{
				missingIdList.Add(inputId);
			}
		}
		ULS.SendTraceTag(825516599u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Retrieved a list of objects");
	}

	internal void GetItems<T>(List<T> itemList, TermStore termStore, ICollection<Guid> inputIdList, out List<Guid> missingIdList) where T : SharedItem
	{
		CommonUtilities.ConfirmNotNull(itemList, "itemList");
		CommonUtilities.ConfirmNotNull(inputIdList, "inputIdList");
		ULS.SendTraceTag(825516600u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Retrieving a list of objects");
		missingIdList = new List<Guid>();
		foreach (Guid inputId in inputIdList)
		{
			T itemFromSandboxOrCache = GetItemFromSandboxOrCache<T>(termStore, inputId);
			if (itemFromSandboxOrCache != null)
			{
				itemList.Add(itemFromSandboxOrCache);
			}
			else
			{
				missingIdList.Add(inputId);
			}
		}
		ULS.SendTraceTag(825516641u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Retrieved a list of objects");
	}

	internal List<SharedItemKey> GetAllKeys()
	{
		return sharedItemWrapperCache.GetAllKeys();
	}

	internal void RemoveAllCachedTermsInTermSet(Guid partitionId, int termSetId, DateTime changeTime)
	{
		sharedItemWrapperCache.RemoveAllCachedTermsInTermSet(new SharedItemInternalKey(partitionId, termSetId), changeTime);
	}

	internal void RemoveCachedItems(Guid partitionId, List<int> idList, DateTime changeTime)
	{
		sharedItemWrapperCache.RemoveCachedItems(partitionId, idList, changeTime);
	}

	internal SharedItem GetSharedItem(Guid partitionId, Guid uniqueId)
	{
		return sharedItemWrapperCache.GetItem(partitionId, uniqueId)?.Item;
	}

	internal SharedItem GetSharedItem(Guid partitionId, int itemId)
	{
		SharedItemInternalKey key = new SharedItemInternalKey(partitionId, itemId);
		return sharedItemWrapperCache[key]?.Item;
	}
}
internal class SharedItemCache<T> : SharedItemCache where T : SharedItem
{
	internal SharedItemCache(TaxonomyCache taxonomyCache)
		: base(GetItemTypeForType(typeof(T)), taxonomyCache)
	{
	}

	private static ItemType GetItemTypeForType(Type type)
	{
		if (type == typeof(SharedGroup))
		{
			return ItemType.Group;
		}
		if (type == typeof(SharedTermSet))
		{
			return ItemType.TermSet;
		}
		if (type == typeof(SharedTerm))
		{
			return ItemType.Term;
		}
		throw new InvalidOperationException(Resources.GetString("TaxonomyUnexpectedState"));
	}

	internal T GetItem(Guid partitionId, Guid uniqueId)
	{
		return (T)GetSharedItem(partitionId, uniqueId);
	}

	internal T GetItem(Guid partitionId, int itemId)
	{
		return (T)GetSharedItem(partitionId, itemId);
	}
}
