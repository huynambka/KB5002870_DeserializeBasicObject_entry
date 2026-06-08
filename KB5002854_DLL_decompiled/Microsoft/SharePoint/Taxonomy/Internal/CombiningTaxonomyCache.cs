using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal abstract class CombiningTaxonomyCache : TaxonomyCache
{
	private volatile bool globalOffline;

	private readonly ReaderWriterLock dataLock = new ReaderWriterLock();

	private readonly ReaderWriterLock localDataLock = new ReaderWriterLock();

	private readonly SharedItemCache<SharedTerm> termCache;

	private readonly SharedItemCache<SharedTermSet> termSetCache;

	private readonly SharedItemCache<SharedGroup> groupCache;

	private readonly SiteAndTermToWssIdCache wssIdCache;

	private Dictionary<Guid, Tuple<SharedItemCache, SharedItemCache, SharedItemCache>> localCaches;

	private Dictionary<int, ICombinableCache> combinableCaches;

	private int cacheIndex;

	private readonly Dictionary<Guid, SharedTermStore> termStoreData;

	private Dictionary<SharedItemKey, UpdateToken> updateTokenForTermSets = new Dictionary<SharedItemKey, UpdateToken>();

	private int maximumCacheSize = 2000;

	private double cacheSizeReductionAmount = 0.75;

	private double countSizeReductionAmount = 0.25;

	private double trimmingThreshold = 1.1;

	internal override SiteAndTermToWssIdCache WssIdCache => wssIdCache;

	private int CacheSize
	{
		get
		{
			int num = 0;
			foreach (ICombinableCache value in combinableCaches.Values)
			{
				num = checked(num + value.CombinableCacheSize);
			}
			return num;
		}
	}

	protected int TermStoreCount
	{
		get
		{
			AcquireTermStoreDataReaderLock();
			try
			{
				return termStoreData.Count;
			}
			finally
			{
				ReleaseTermStoreDataReaderLock();
			}
		}
	}

	protected ReaderWriterLock DataLock => dataLock;

	internal CombiningTaxonomyCache(Guid sharedServiceId)
		: base(sharedServiceId)
	{
		combinableCaches = new Dictionary<int, ICombinableCache>();
		termCache = new SharedItemCache<SharedTerm>(this);
		termSetCache = new SharedItemCache<SharedTermSet>(this);
		groupCache = new SharedItemCache<SharedGroup>(this);
		wssIdCache = new SiteAndTermToWssIdCache(this);
		localCaches = new Dictionary<Guid, Tuple<SharedItemCache, SharedItemCache, SharedItemCache>>();
		termStoreData = new Dictionary<Guid, SharedTermStore>();
	}

	internal override void Add(SharedItem item, bool forceAdd, Guid contextWebId)
	{
		CommonUtilities.ConfirmNotNull(item, "item");
		SharedItemCache sharedItemCache = null;
		if (item is SharedTerm)
		{
			sharedItemCache = ((!(contextWebId == Guid.Empty)) ? GetLocalCache(contextWebId, ItemType.Term, addIfMissing: true) : termCache);
			sharedItemCache.Add((SharedTerm)item, forceAdd);
		}
		else if (item is SharedTermSet)
		{
			sharedItemCache = ((!(contextWebId == Guid.Empty)) ? GetLocalCache(contextWebId, ItemType.TermSet, addIfMissing: true) : termSetCache);
			sharedItemCache.Add((SharedTermSet)item, forceAdd);
		}
		else if (item is SharedGroup)
		{
			sharedItemCache = ((!(contextWebId == Guid.Empty)) ? GetLocalCache(contextWebId, ItemType.Group, addIfMissing: true) : groupCache);
			sharedItemCache.Add((SharedGroup)item, forceAdd);
		}
	}

	internal override void Flush()
	{
		ULS.SendTraceTag(2020240232u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Flushing the cache.");
		termCache.Flush();
		termSetCache.Flush();
		groupCache.Flush();
		WssIdCache.Flush();
		FlushTermStoreData();
		FlushAllUpdateTokens();
	}

	internal override void Flush(Guid partitionId)
	{
		ULS.SendTraceTag(1647406964u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Flushing the cache for partition {0}.", partitionId.ToString());
		termCache.Flush(partitionId);
		termSetCache.Flush(partitionId);
		groupCache.Flush(partitionId);
		WssIdCache.Flush();
		FlushTermStoreData(partitionId);
		FlushUpdateTokenForTermSets(partitionId);
	}

	internal override void Register(ICombinableCache cacheObject)
	{
		combinableCaches.Add(cacheIndex, cacheObject);
		checked
		{
			cacheIndex++;
		}
	}

	internal override void MaintainCacheByUsage()
	{
		int cacheSize = CacheSize;
		if (maximumCacheSize <= 0 || !((double)cacheSize > (double)maximumCacheSize * trimmingThreshold))
		{
			return;
		}
		ULS.SendTraceTag(825517872u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Maintaining cache size by usage");
		checked
		{
			int num = (int)((double)maximumCacheSize * cacheSizeReductionAmount);
			if (num < 1)
			{
				num = 1;
			}
			int sizeToRemove = cacheSize - num;
			ULS.SendTraceTag(825517879u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Calculating which cache entries should be removed.");
			CountableEntry[] array = null;
			int num2 = 0;
			foreach (ICombinableCache value in combinableCaches.Values)
			{
				int entryCount = 0;
				CountableEntry[] array2 = value.RemoveIfAlone(sizeToRemove, countSizeReductionAmount, ref entryCount);
				if (array == null)
				{
					array = new CountableEntry[entryCount];
				}
				else
				{
					Array.Resize(ref array, array.Length + entryCount);
				}
				for (int i = 0; i < entryCount; i++)
				{
					array[num2 + i] = array2[i];
				}
				num2 = array.Length;
			}
			Array.Sort(array);
			ULS.SendTraceTag(825517921u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Removing cache entries.");
			SharedItemCache sharedItemCache = null;
			CountableEntry[] array3 = array;
			foreach (CountableEntry countableEntry in array3)
			{
				if (CacheSize < num)
				{
					break;
				}
				switch (countableEntry.Type)
				{
				case ItemType.Term:
					sharedItemCache = termCache;
					break;
				case ItemType.TermSet:
					sharedItemCache = termSetCache;
					break;
				case ItemType.Group:
					sharedItemCache = groupCache;
					break;
				}
				sharedItemCache.RemoveKey(countableEntry.SharedItemInternalKey);
			}
			ULS.SendTraceTag(825517922u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Cache maintenance is done.");
			if (CacheSize > num)
			{
				ULS.SendTraceTag(1954179704u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "While attempting to trim cache, removed all selected items but the estimated size is still: {0}, desired final size: {1}.", CacheSize.ToString(CultureInfo.InvariantCulture), num.ToString(CultureInfo.InvariantCulture));
				Flush();
			}
		}
	}

	internal override void RemoveItem(SharedItem item)
	{
		SharedItemCache sharedItemCache = null;
		if (item is SharedTerm)
		{
			sharedItemCache = termCache;
		}
		else if (item is SharedTermSet)
		{
			sharedItemCache = termSetCache;
		}
		else if (item is SharedGroup)
		{
			sharedItemCache = groupCache;
		}
		sharedItemCache.RemoveKey(item.SharedItemInternalKey);
	}

	internal override T GetItemFromSandboxOrCache<T>(TermStore termStore, int itemInternalId, ItemType itemType)
	{
		T val = null;
		SharedItemCache itemCache = GetItemCache(itemType);
		if (itemCache != null)
		{
			val = itemCache.GetItemFromSandboxOrCache<T>(termStore, itemInternalId);
			if (val == null && !termStore.IsOnline)
			{
				Guid webIdForPersistedTermSet = termStore.Session.WebIdForPersistedTermSet;
				if (webIdForPersistedTermSet != Guid.Empty)
				{
					itemCache = GetLocalCache(webIdForPersistedTermSet, itemType);
					if (itemCache != null)
					{
						val = itemCache.GetItemFromSandboxOrCache<T>(termStore, itemInternalId);
					}
				}
			}
			if (val != null && val.PartitionId != termStore.PartitionId)
			{
				val = null;
				ULS.SendTraceTag(830041953u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "The request was trying to access an item '{0}' in partition '{1}'. Current partition Id is '{2}'.", val.Id, val.PartitionId, termStore.PartitionId);
			}
		}
		return val;
	}

	internal override T GetItemFromSandboxOrCache<T>(TermStore termStore, Guid itemUniqueId, ItemType itemType)
	{
		T val = null;
		SharedItemCache itemCache = GetItemCache(itemType);
		if (itemCache != null)
		{
			val = itemCache.GetItemFromSandboxOrCache<T>(termStore, itemUniqueId);
			if (val == null && !termStore.IsOnline)
			{
				Guid webIdForPersistedTermSet = termStore.Session.WebIdForPersistedTermSet;
				if (webIdForPersistedTermSet != Guid.Empty)
				{
					itemCache = GetLocalCache(webIdForPersistedTermSet, itemType);
					if (itemCache != null)
					{
						val = itemCache.GetItemFromSandboxOrCache<T>(termStore, itemUniqueId);
					}
				}
			}
			if (val != null && val.PartitionId != termStore.PartitionId)
			{
				val = null;
				ULS.SendTraceTag(830041954u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "The request was trying to access an item '{0}' in partition '{1}'. Current partition Id is '{2}'.", val.UniqueId, val.PartitionId, termStore.PartitionId);
			}
		}
		return val;
	}

	internal override void GetItemsFromSandboxOrCache<T>(List<T> itemList, TermStore termStore, ICollection<int> inputIdList, ItemType sharedItemType, out List<int> missingIdList)
	{
		SharedItemCache itemCache = GetItemCache(sharedItemType);
		if (itemCache != null)
		{
			itemCache.GetItems(itemList, termStore, inputIdList, out missingIdList);
			if (missingIdList.Count > 0 && !termStore.IsOnline)
			{
				Guid webIdForPersistedTermSet = termStore.Session.WebIdForPersistedTermSet;
				if (webIdForPersistedTermSet != Guid.Empty)
				{
					itemCache = GetLocalCache(webIdForPersistedTermSet, sharedItemType);
					if (itemCache != null)
					{
						inputIdList = missingIdList;
						missingIdList = null;
						itemCache.GetItems(itemList, termStore, inputIdList, out missingIdList);
					}
				}
			}
			List<T> list = new List<T>();
			foreach (T item in itemList)
			{
				T current = item;
				if (current.PartitionId != termStore.PartitionId)
				{
					list.Add(current);
					ULS.SendTraceTag(830041958u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "The request was trying to access an item '{0}' in partition '{1}'. Current partition Id is '{2}'.", current.Id, current.PartitionId, termStore.PartitionId);
				}
			}
			{
				foreach (T item2 in list)
				{
					itemList.Remove(item2);
				}
				return;
			}
		}
		missingIdList = new List<int>();
	}

	internal override void GetItemsFromSandboxOrCache<T>(List<T> itemList, TermStore termStore, ICollection<Guid> inputIdList, ItemType sharedItemType, out List<Guid> missingIdList)
	{
		SharedItemCache itemCache = GetItemCache(sharedItemType);
		missingIdList = new List<Guid>();
		if (itemCache != null)
		{
			itemCache.GetItems(itemList, termStore, inputIdList, out missingIdList);
			if (missingIdList.Count > 0 && !termStore.IsOnline)
			{
				Guid webIdForPersistedTermSet = termStore.Session.WebIdForPersistedTermSet;
				if (webIdForPersistedTermSet != Guid.Empty)
				{
					itemCache = GetLocalCache(webIdForPersistedTermSet, sharedItemType);
					if (itemCache != null)
					{
						inputIdList = missingIdList;
						missingIdList = null;
						itemCache.GetItems(itemList, termStore, inputIdList, out missingIdList);
					}
				}
			}
			List<T> list = new List<T>();
			foreach (T item in itemList)
			{
				T current = item;
				if (current.PartitionId != termStore.PartitionId)
				{
					list.Add(current);
					ULS.SendTraceTag(830041962u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "The request was trying to access an item '{0}' in partition '{1}'. Current partition Id is '{2}'.", current.UniqueId, current.PartitionId, termStore.PartitionId);
				}
			}
			{
				foreach (T item2 in list)
				{
					itemList.Remove(item2);
				}
				return;
			}
		}
		missingIdList = new List<Guid>();
	}

	private void InvalidateUpdateTokenForTermSetWhileLocked(SharedItemKey termSetKey)
	{
		updateTokenForTermSets[termSetKey] = UpdateToken.CreateUnique();
	}

	private void FlushUpdateTokenForTermSets(Guid partitionId)
	{
		AcquireTermStoreDataWriterLock();
		try
		{
			foreach (SharedItemKey item in updateTokenForTermSets.Keys.ToList())
			{
				if (item.PartitionId == partitionId)
				{
					updateTokenForTermSets.Remove(item);
				}
			}
		}
		finally
		{
			ReleaseTermStoreDataWriterLock();
		}
	}

	internal override UpdateToken GetUpdateTokenForTermSet(Guid partitionId, Guid termSetId)
	{
		AcquireTermStoreDataReaderLock();
		try
		{
			SharedItemKey key = new SharedItemKey(partitionId, termSetId);
			if (updateTokenForTermSets.TryGetValue(key, out var value))
			{
				return value;
			}
			return TaxonomyCache.UnknownStateUpdateToken;
		}
		finally
		{
			ReleaseTermStoreDataReaderLock();
		}
	}

	private void FlushAllUpdateTokens()
	{
		AcquireTermStoreDataWriterLock();
		try
		{
			updateTokenForTermSets.Clear();
		}
		finally
		{
			ReleaseTermStoreDataWriterLock();
		}
	}

	internal override void SetGlobalServiceOnlineState(bool value, Guid? contentDatabaseId, Exception exception)
	{
		if (globalOffline == value)
		{
			return;
		}
		globalOffline = value;
		if (value)
		{
			SPUserEngagement.WriteDiagnosticEvent("Taxonomy_TermStoreState_Online", new Dictionary<string, object> { { "ContentDatabaseId", contentDatabaseId } });
			return;
		}
		string value2 = string.Empty;
		string value3 = string.Empty;
		if (exception != null)
		{
			value2 = exception.GetType().Name;
			value3 = exception.Message.Substring(0, Math.Min(exception.Message.Length, 100));
		}
		SPUserEngagement.WriteDiagnosticEvent("Taxonomy_TermStoreState_Offline", new Dictionary<string, object>
		{
			{ "ContentDatabaseId", contentDatabaseId },
			{ "ExceptionType", value2 },
			{ "ExceptionMessage", value3 }
		});
	}

	protected void UpdateStatusForTermStores(bool isOnline, bool isAccessDenied, MetadataWebServiceApplicationProxy applicationProxy)
	{
		try
		{
			AcquireTermStoreDataWriterLock();
			foreach (SharedTermStore item in termStoreData.Values.ToList())
			{
				try
				{
					bool doLogEvent = true;
					if (item != null)
					{
						item.SetIsOnlineAndIsAccessDeniedState(isOnline, isAccessDenied, ((SPPersistedObject)applicationProxy).DisplayName, doLogEvent);
						doLogEvent = false;
						if (isOnline && !item.IsInitialized)
						{
							FlushTermStoreData();
						}
					}
				}
				catch (Exception ex)
				{
					if (!isOnline)
					{
						ULS.SendTraceTag(1714971250u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Failed to get term store partition during cache check for changes.  Proxy '{0}'. Exception: {1}", ((SPPersistedObject)applicationProxy).DisplayName, ex.ToString());
					}
					else
					{
						ULS.SendTraceTag(1714971251u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Failed to get term store partition during cache check for changes.  Proxy '{0}'. Exception: {1}", ((SPPersistedObject)applicationProxy).DisplayName, ex.ToString());
					}
				}
			}
		}
		finally
		{
			ReleaseTermStoreDataWriterLock();
		}
	}

	internal override SharedTermStore GetTermStoreData(Guid partitionId)
	{
		AcquireTermStoreDataReaderLock();
		try
		{
			if (termStoreData.ContainsKey(partitionId))
			{
				return termStoreData[partitionId];
			}
			return null;
		}
		finally
		{
			ReleaseTermStoreDataReaderLock();
		}
	}

	private void FlushTermStoreData()
	{
		AcquireTermStoreDataWriterLock();
		try
		{
			termStoreData.Clear();
			OnFlushTermStoreData();
		}
		finally
		{
			ReleaseTermStoreDataWriterLock();
		}
	}

	protected virtual void OnFlushTermStoreData()
	{
	}

	internal override void FlushTermStoreData(Guid partitionId)
	{
		AcquireTermStoreDataWriterLock();
		try
		{
			termStoreData.Remove(partitionId);
		}
		finally
		{
			ReleaseTermStoreDataWriterLock();
		}
	}

	internal override void AddTermStoreData(Guid partitionId, SharedTermStore sharedTermStore)
	{
		AcquireTermStoreDataWriterLock();
		try
		{
			sharedTermStore.InCache = true;
			termStoreData[partitionId] = sharedTermStore;
			if (sharedTermStore.IsOnline)
			{
				OnAddTermStoreData(sharedTermStore);
			}
		}
		finally
		{
			ReleaseTermStoreDataWriterLock();
		}
	}

	protected virtual void OnAddTermStoreData(SharedTermStore sharedTermStore)
	{
	}

	private SharedItemCache GetLocalCache(Guid webId, ItemType itemType)
	{
		return GetLocalCache(webId, itemType, addIfMissing: false);
	}

	private SharedItemCache GetLocalCache(Guid webId, ItemType itemType, bool addIfMissing)
	{
		Tuple<SharedItemCache, SharedItemCache, SharedItemCache> value = null;
		SharedItemCache result = null;
		try
		{
			AcquireLocalDataReaderLock();
			if (!localCaches.TryGetValue(webId, out value))
			{
				value = null;
			}
		}
		finally
		{
			ReleaseLocalDataReaderLock();
		}
		if (value == null && addIfMissing)
		{
			try
			{
				AcquireLocalDataWriterLock();
				if (!localCaches.ContainsKey(webId))
				{
					value = new Tuple<SharedItemCache, SharedItemCache, SharedItemCache>(new SharedItemCache<SharedGroup>(this), new SharedItemCache<SharedTermSet>(this), new SharedItemCache<SharedTerm>(this));
					localCaches[webId] = value;
				}
			}
			finally
			{
				ReleaseLocalDataWriterLock();
			}
		}
		if (value != null)
		{
			switch (itemType)
			{
			case ItemType.Group:
				result = value.Item1;
				break;
			case ItemType.TermSet:
				result = value.Item2;
				break;
			case ItemType.Term:
				result = value.Item3;
				break;
			}
		}
		return result;
	}

	private void AcquireTermStoreDataReaderLock()
	{
		dataLock.AcquireReaderLock(-1);
	}

	private void ReleaseTermStoreDataReaderLock()
	{
		dataLock.ReleaseReaderLock();
	}

	private void AcquireTermStoreDataWriterLock()
	{
		dataLock.AcquireWriterLock(-1);
	}

	private void ReleaseTermStoreDataWriterLock()
	{
		dataLock.ReleaseWriterLock();
	}

	private void AcquireLocalDataReaderLock()
	{
		localDataLock.AcquireReaderLock(-1);
	}

	private void ReleaseLocalDataReaderLock()
	{
		localDataLock.ReleaseReaderLock();
	}

	private void AcquireLocalDataWriterLock()
	{
		localDataLock.AcquireWriterLock(-1);
	}

	private void ReleaseLocalDataWriterLock()
	{
		localDataLock.ReleaseWriterLock();
	}

	private SharedItemCache GetItemCache(ItemType itemType)
	{
		SharedItemCache result = null;
		switch (itemType)
		{
		case ItemType.Term:
			result = termCache;
			break;
		case ItemType.TermSet:
			result = termSetCache;
			break;
		case ItemType.Group:
			result = groupCache;
			break;
		default:
			ULS.SendTraceTag(830041963u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Found invalid ItemType when trying to get cache: {0}", itemType.ToString());
			break;
		}
		return result;
	}

	protected void FlushLocalCaches()
	{
		bool flag = false;
		List<SharedItemCache> list = null;
		try
		{
			AcquireLocalDataReaderLock();
			flag = localCaches.Count > 0;
		}
		finally
		{
			ReleaseLocalDataReaderLock();
		}
		if (flag)
		{
			try
			{
				AcquireLocalDataWriterLock();
				list = new List<SharedItemCache>();
				foreach (Tuple<SharedItemCache, SharedItemCache, SharedItemCache> value in localCaches.Values)
				{
					if (value != null && value.Item2 != null)
					{
						list.Add(value.Item2);
					}
				}
				localCaches.Clear();
			}
			finally
			{
				ReleaseLocalDataWriterLock();
			}
		}
		if (list == null)
		{
			return;
		}
		AcquireTermStoreDataWriterLock();
		try
		{
			foreach (SharedItemCache item in list)
			{
				foreach (SharedItemKey allKey in item.GetAllKeys())
				{
					InvalidateUpdateTokenForTermSetWhileLocked(allKey);
				}
			}
		}
		finally
		{
			ReleaseTermStoreDataWriterLock();
		}
	}

	protected DateTime InvalidateCacheWhileLocked(List<ChangedItem> changedItems)
	{
		ULS.SendTraceTag(825517936u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Invalidating cache");
		DateTime dateTime = DateTime.MinValue;
		foreach (ChangedItem changedItem in changedItems)
		{
			switch (changedItem.ItemType)
			{
			case ChangedItemType.Term:
				InvalidateTermWhileLocked(changedItem as ChangedTerm);
				break;
			case ChangedItemType.TermSet:
				InvalidateTermSetWhileLocked(changedItem as ChangedTermSet);
				break;
			case ChangedItemType.Group:
				InvalidateGroup(changedItem as ChangedGroup);
				break;
			case ChangedItemType.TermStore:
				InvalidateTermStore(changedItem);
				break;
			case ChangedItemType.Site:
				InvalidateSite(changedItem as ChangedSite);
				break;
			}
			if (changedItem.ChangedTime > dateTime)
			{
				dateTime = changedItem.ChangedTime;
			}
		}
		ULS.SendTraceTag(825517938u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End of invalidating cache");
		return dateTime;
	}

	private void InvalidateTermWhileLocked(ChangedTerm changedTerm)
	{
		if (changedTerm == null)
		{
			return;
		}
		ULS.SendTraceTag(825517939u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Invalidating a Term from the cache.");
		SharedTerm item = termCache.GetItem(changedTerm.PartitionId, changedTerm.Id);
		switch (changedTerm.Operation)
		{
		case ChangedOperationType.Edit:
			if (changedTerm.HasAnyDefaultLabelChanged)
			{
				HandleTermAndItsDependencies(changedTerm.PartitionId, changedTerm, item, changedTerm.Operation);
			}
			else if (item != null)
			{
				HandleEdit(item, termCache, changedTerm);
			}
			break;
		case ChangedOperationType.Add:
		case ChangedOperationType.Delete:
		case ChangedOperationType.Move:
		case ChangedOperationType.Copy:
		case ChangedOperationType.Merge:
			HandleTermAndItsDependencies(changedTerm.PartitionId, changedTerm, item, changedTerm.Operation);
			HandleUsedTerms(changedTerm, changedTerm.Operation);
			break;
		}
		SharedItemKey termSetKey = new SharedItemKey(changedTerm.PartitionId, changedTerm.TermSetId);
		InvalidateUpdateTokenForTermSetWhileLocked(termSetKey);
	}

	private void InvalidateTermSetWhileLocked(ChangedTermSet changedTermSet)
	{
		CommonUtilities.ConfirmNotNull(changedTermSet, "changedTermSet");
		ULS.SendTraceTag(825517940u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Invalidating a TermSet from the cache.");
		SharedTermSet item = termSetCache.GetItem(changedTermSet.PartitionId, changedTermSet.Id);
		switch (changedTermSet.Operation)
		{
		case ChangedOperationType.Edit:
			if (item != null)
			{
				HandleEdit(item, termSetCache, changedTermSet);
			}
			break;
		case ChangedOperationType.Add:
		case ChangedOperationType.Delete:
		case ChangedOperationType.Move:
		case ChangedOperationType.Copy:
			HandleTermSetAndItsDependencies(changedTermSet, item, changedTermSet.Operation);
			break;
		}
		SharedItemKey termSetKey = new SharedItemKey(changedTermSet.PartitionId, changedTermSet.Id);
		InvalidateUpdateTokenForTermSetWhileLocked(termSetKey);
	}

	private void InvalidateTermStore(ChangedItem item)
	{
		if (item.PartitionId == CommonUtilities.AllPartitionsId)
		{
			if (item.Operation == ChangedOperationType.Edit)
			{
				ULS.SendTraceTag(7366227u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Flushing entire TaxonomyCache due to all-partition TermStore Edit event");
				Flush();
			}
			else
			{
				ULS.SendTraceTag(7989385u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "TaxonomyCache ignoring all-partition {0} event", item.Operation);
			}
		}
		else if (item.Operation == ChangedOperationType.Delete)
		{
			ULS.SendTraceTag(7989386u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Flushing all TaxonomyCache objects for partition {0} due to TermStore Delete event", item.PartitionId);
			Flush(item.PartitionId);
		}
		else if (item.Operation == ChangedOperationType.Import)
		{
			ULS.SendTraceTag(7989387u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Flushing all TaxonomyCache objects for partition {0} due to TermStore Import event", item.PartitionId);
			Flush(item.PartitionId);
		}
		else if (item.Operation == ChangedOperationType.Move)
		{
			ULS.SendTraceTag(7989388u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Flushing all TaxonomyCache objects for partition {0} due to TermStore Move event", item.PartitionId);
			Flush(item.PartitionId);
		}
		else if (item is ChangedTermStore changedTermStore && (changedTermStore.IsDefaultLanguageChanged || (item.Operation == ChangedOperationType.Add && changedTermStore.ChangedLanguage != 0)))
		{
			ULS.SendTraceTag(7989389u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Flushing all TaxonomyCache objects for partition {0} due to TermStore language change", item.PartitionId);
			Flush(item.PartitionId);
		}
		else
		{
			ULS.SendTraceTag(7989390u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Flushing the TermStore object for partition {0} due to {1} change event", item.PartitionId, item.Operation);
			FlushTermStoreData(item.PartitionId);
		}
	}

	private void InvalidateSite(ChangedSite changedSite)
	{
		CommonUtilities.ConfirmNotNull(changedSite, "changedSite");
		ULS.SendTraceTag(1647801716u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Invalidating a Site from the cache.");
		WssIdCache.Invalidate(changedSite.SiteId, changedSite.TermSetId, changedSite.TermId);
	}

	private void InvalidateGroup(ChangedGroup changedGroup)
	{
		CommonUtilities.ConfirmNotNull(changedGroup, "changedGroup");
		ULS.SendTraceTag(825517941u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Invalidating a Group from the cache.");
		SharedGroup item = groupCache.GetItem(changedGroup.PartitionId, changedGroup.Id);
		SharedTermStore sharedTermStore = null;
		switch (changedGroup.Operation)
		{
		case ChangedOperationType.Edit:
			if (item != null)
			{
				HandleEdit(item, groupCache, changedGroup);
			}
			break;
		case ChangedOperationType.Add:
			if (item == null)
			{
				sharedTermStore = GetTermStoreData(changedGroup.PartitionId);
				if (sharedTermStore != null && !sharedTermStore.GroupIds.Contains(changedGroup.InternalId))
				{
					FlushTermStoreData(changedGroup.PartitionId);
				}
			}
			break;
		case ChangedOperationType.Delete:
			if (item != null)
			{
				groupCache.RemoveKey(item.SharedItemInternalKey);
				sharedTermStore = GetTermStoreData(changedGroup.PartitionId);
				if (sharedTermStore != null && sharedTermStore.GroupIds.Contains(item.Id))
				{
					FlushTermStoreData(changedGroup.PartitionId);
				}
			}
			else
			{
				sharedTermStore = GetTermStoreData(changedGroup.PartitionId);
				if (sharedTermStore != null && sharedTermStore.GroupIds.Contains(changedGroup.InternalId))
				{
					FlushTermStoreData(changedGroup.PartitionId);
				}
			}
			break;
		}
	}

	private static void HandleEdit(SharedItem cachedItem, SharedItemCache itemCache, ChangedItem changedItem)
	{
		if (cachedItem.LastModifiedTime < changedItem.ChangedTime)
		{
			itemCache.RemoveKey(cachedItem.SharedItemInternalKey);
		}
	}

	private void HandleTermSetAndItsDependencies(ChangedTermSet changedTermSet, SharedTermSet cachedTermSet, ChangedOperationType operationType)
	{
		if (cachedTermSet != null)
		{
			InvalidateItem(termSetCache, cachedTermSet, changedTermSet.ChangedTime);
		}
		SharedGroup item = groupCache.GetItem(changedTermSet.PartitionId, changedTermSet.GroupId);
		if (item != null)
		{
			InvalidateItem(groupCache, item, changedTermSet.ChangedTime);
		}
		if (operationType == ChangedOperationType.Move)
		{
			SharedGroup item2 = groupCache.GetItem(changedTermSet.PartitionId, changedTermSet.FromGroupId);
			if (item2 != null)
			{
				InvalidateItem(groupCache, item2, changedTermSet.ChangedTime);
			}
		}
		if (operationType == ChangedOperationType.Delete || operationType == ChangedOperationType.Copy)
		{
			int termSetId = ((operationType != ChangedOperationType.Copy) ? changedTermSet.InternalId : changedTermSet.FromTermSetInternalId);
			termCache.RemoveAllCachedTermsInTermSet(changedTermSet.PartitionId, termSetId, changedTermSet.ChangedTime);
		}
	}

	private void HandleUsedTerms(ChangedTerm changedTerm, ChangedOperationType changedOperationType)
	{
		if (changedOperationType == ChangedOperationType.Merge || changedOperationType == ChangedOperationType.Move || changedOperationType == ChangedOperationType.Delete)
		{
			WssIdCache.Invalidate(changedTerm.TermSetId, changedTerm.Id);
		}
	}

	private void HandleTermAndItsDependencies(Guid partitionId, ChangedTerm changedTerm, SharedTerm cachedTerm, ChangedOperationType operationType)
	{
		if (cachedTerm != null)
		{
			InvalidateItem(termCache, cachedTerm, changedTerm.ChangedTime);
		}
		int parentTermId = changedTerm.ParentTermId;
		if (parentTermId != 0)
		{
			SharedTerm item = termCache.GetItem(changedTerm.PartitionId, parentTermId);
			if (item != null)
			{
				InvalidateItem(termCache, item, changedTerm.ChangedTime);
			}
		}
		else
		{
			SharedTermSet item2 = termSetCache.GetItem(partitionId, changedTerm.TermSetId);
			if (item2 != null)
			{
				InvalidateItem(termSetCache, item2, changedTerm.ChangedTime);
			}
		}
		if (operationType == ChangedOperationType.Move)
		{
			if (changedTerm.FromParentTermId != 0)
			{
				SharedTerm item3 = termCache.GetItem(changedTerm.PartitionId, changedTerm.FromParentTermId);
				if (item3 != null)
				{
					InvalidateItem(termCache, item3, changedTerm.ChangedTime);
				}
			}
			else if (changedTerm.FromTermSetId != 0)
			{
				SharedTermSet item4 = termSetCache.GetItem(changedTerm.PartitionId, changedTerm.FromTermSetId);
				if (item4 != null)
				{
					InvalidateItem(termSetCache, item4, changedTerm.ChangedTime);
				}
			}
		}
		if (operationType == ChangedOperationType.Merge)
		{
			SharedTerm item5 = termCache.GetItem(changedTerm.PartitionId, changedTerm.MergeTargetTermId);
			if (item5 != null)
			{
				InvalidateItem(termCache, item5, changedTerm.ChangedTime);
			}
		}
		if (operationType == ChangedOperationType.Delete || operationType == ChangedOperationType.Move || operationType == ChangedOperationType.Merge)
		{
			termCache.RemoveCachedItems(changedTerm.PartitionId, changedTerm.AffectedChildTermIds, changedTerm.ChangedTime);
		}
	}

	private static bool InvalidateItem(SharedItemCache itemCache, SharedItem cachedItem, DateTime changedTime)
	{
		if (cachedItem.LastModifiedTime < changedTime)
		{
			itemCache.RemoveKey(cachedItem.SharedItemInternalKey);
			return true;
		}
		return false;
	}
}
