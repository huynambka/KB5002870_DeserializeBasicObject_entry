using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SharedItemManager
{
	private TermStore termStore;

	private DataAccessManager dataAccessManager;

	internal TermStore TermStore => termStore;

	private TaxonomyCache Cache => TermStore.Cache;

	private DataAccessManager DataAccessManager
	{
		get
		{
			TermStore.RequireOnline();
			return dataAccessManager;
		}
	}

	private SharedItemManager()
	{
	}

	internal SharedItemManager(TermStore termStore, DataAccessManager dataAccessManager)
	{
		CommonUtilities.ConfirmNotNull(termStore, "termStore");
		CommonUtilities.ConfirmNotNull(dataAccessManager, "dataAccessManager");
		this.termStore = termStore;
		this.dataAccessManager = dataAccessManager;
	}

	internal List<SharedTerm> GetTerms(ICollection<int> termIds)
	{
		using TaxonomyCacheStatistics taxonomyCacheStatistics = new TaxonomyCacheStatistics(ItemType.Term);
		List<SharedTerm> terms = null;
		List<int> missingIdList = null;
		if (!TryGetTerms(termIds, out terms, out missingIdList))
		{
			taxonomyCacheStatistics.IncrementCacheMisses();
			List<SharedTerm> terms2 = DataAccessManager.GetTerms(missingIdList);
			foreach (SharedTerm item in terms2)
			{
				terms.Add(item);
				Cache.Add(item);
			}
		}
		else
		{
			taxonomyCacheStatistics.IncrementCacheHits();
		}
		return SortItemList(termIds, terms);
	}

	internal bool TryGetTerms(ICollection<int> termIds, out List<SharedTerm> terms, out List<int> missingIdList)
	{
		terms = new List<SharedTerm>();
		bool result = false;
		missingIdList = null;
		if (termIds.Count != 0)
		{
			Cache.GetItemsFromSandboxOrCache(terms, TermStore, termIds, ItemType.Term, out missingIdList);
			if (missingIdList.Count == 0)
			{
				result = true;
			}
		}
		else
		{
			result = true;
		}
		return result;
	}

	internal SharedTerm GetTerm(int termId)
	{
		using TaxonomyCacheStatistics taxonomyCacheStatistics = new TaxonomyCacheStatistics(ItemType.Term);
		SharedTerm itemFromSandboxOrCache = Cache.GetItemFromSandboxOrCache<SharedTerm>(TermStore, termId, ItemType.Term);
		if (itemFromSandboxOrCache != null)
		{
			taxonomyCacheStatistics.IncrementCacheHits();
			return itemFromSandboxOrCache;
		}
		taxonomyCacheStatistics.IncrementCacheMisses();
		itemFromSandboxOrCache = DataAccessManager.GetTerm(termId);
		if (itemFromSandboxOrCache != null)
		{
			Cache.Add(itemFromSandboxOrCache);
		}
		return itemFromSandboxOrCache;
	}

	internal List<SharedTerm> GetTerms(ICollection<Guid> termGuids)
	{
		CommonUtilities.ConfirmNotNull(termGuids, "termGuids");
		List<SharedTerm> list = new List<SharedTerm>();
		if (termGuids.Count == 0)
		{
			return list;
		}
		using TaxonomyCacheStatistics taxonomyCacheStatistics = new TaxonomyCacheStatistics(ItemType.Term);
		List<Guid> missingIdList = null;
		Cache.GetItemsFromSandboxOrCache(list, TermStore, termGuids, ItemType.Term, out missingIdList);
		if (missingIdList.Count != 0)
		{
			taxonomyCacheStatistics.IncrementCacheMisses();
			List<SharedItem> terms = DataAccessManager.GetTerms(missingIdList);
			if (terms != null)
			{
				foreach (SharedItem item2 in terms)
				{
					if (item2 is SharedTerm item)
					{
						list.Add(item);
					}
					Cache.Add(item2);
				}
			}
		}
		else
		{
			taxonomyCacheStatistics.IncrementCacheHits();
		}
		return SortItemList(termGuids, list);
	}

	internal SharedTerm GetTerm(Guid termGuid)
	{
		using TaxonomyCacheStatistics taxonomyCacheStatistics = new TaxonomyCacheStatistics(ItemType.Term);
		SharedTerm sharedTerm = Cache.GetItemFromSandboxOrCache<SharedTerm>(TermStore, termGuid, ItemType.Term);
		if (sharedTerm != null)
		{
			taxonomyCacheStatistics.IncrementCacheHits();
			return sharedTerm;
		}
		taxonomyCacheStatistics.IncrementCacheMisses();
		List<SharedItem> term = DataAccessManager.GetTerm(termGuid);
		foreach (SharedItem item in term)
		{
			if (item is SharedTerm sharedTerm2)
			{
				sharedTerm = sharedTerm2;
			}
			Cache.Add(item);
		}
		return sharedTerm;
	}

	internal SharedTerm GetTerm(Guid termGuid, int termSetId)
	{
		using TaxonomyCacheStatistics taxonomyCacheStatistics = new TaxonomyCacheStatistics(ItemType.Term);
		SharedTerm itemFromSandboxOrCache = Cache.GetItemFromSandboxOrCache<SharedTerm>(TermStore, termGuid, ItemType.Term);
		if (itemFromSandboxOrCache != null)
		{
			taxonomyCacheStatistics.IncrementCacheHits();
			return itemFromSandboxOrCache.Memberships.ContainsKey(termSetId) ? itemFromSandboxOrCache : null;
		}
		taxonomyCacheStatistics.IncrementCacheMisses();
		itemFromSandboxOrCache = DataAccessManager.GetTerm(termGuid, termSetId);
		if (itemFromSandboxOrCache != null)
		{
			Cache.Add(itemFromSandboxOrCache);
		}
		return itemFromSandboxOrCache;
	}

	internal List<SharedTermSet> GetTermSets(ICollection<int> termSetIds)
	{
		CommonUtilities.ConfirmNotNull(termSetIds, "termSetIds");
		List<SharedTermSet> list = new List<SharedTermSet>();
		if (termSetIds.Count == 0)
		{
			return list;
		}
		using TaxonomyCacheStatistics taxonomyCacheStatistics = new TaxonomyCacheStatistics(ItemType.TermSet);
		List<int> missingIdList = null;
		Cache.GetItemsFromSandboxOrCache(list, TermStore, termSetIds, ItemType.TermSet, out missingIdList);
		if (missingIdList.Count != 0)
		{
			taxonomyCacheStatistics.IncrementCacheMisses();
			List<SharedTermSet> termSets = DataAccessManager.GetTermSets(missingIdList);
			foreach (SharedTermSet item in termSets)
			{
				list.Add(item);
				Cache.Add(item);
			}
		}
		else
		{
			taxonomyCacheStatistics.IncrementCacheHits();
		}
		return SortItemList(termSetIds, list);
	}

	internal SharedTermSet GetTermSet(int termSetId)
	{
		using TaxonomyCacheStatistics taxonomyCacheStatistics = new TaxonomyCacheStatistics(ItemType.TermSet);
		SharedTermSet itemFromSandboxOrCache = Cache.GetItemFromSandboxOrCache<SharedTermSet>(TermStore, termSetId, ItemType.TermSet);
		if (itemFromSandboxOrCache != null)
		{
			taxonomyCacheStatistics.IncrementCacheHits();
			return itemFromSandboxOrCache;
		}
		taxonomyCacheStatistics.IncrementCacheMisses();
		itemFromSandboxOrCache = DataAccessManager.GetTermSet(termSetId);
		if (itemFromSandboxOrCache != null)
		{
			Cache.Add(itemFromSandboxOrCache);
		}
		return itemFromSandboxOrCache;
	}

	internal SharedTermSet GetTermSet(Guid termSetGuid)
	{
		using TaxonomyCacheStatistics taxonomyCacheStatistics = new TaxonomyCacheStatistics(ItemType.TermSet);
		SharedTermSet sharedTermSet = Cache.GetItemFromSandboxOrCache<SharedTermSet>(TermStore, termSetGuid, ItemType.TermSet);
		if (sharedTermSet != null)
		{
			taxonomyCacheStatistics.IncrementCacheHits();
			return sharedTermSet;
		}
		taxonomyCacheStatistics.IncrementCacheMisses();
		List<SharedItem> termSet = DataAccessManager.GetTermSet(termSetGuid);
		if (termSet != null && termSet.Count > 0)
		{
			foreach (SharedItem item in termSet)
			{
				if (item is SharedTermSet sharedTermSet2)
				{
					sharedTermSet = sharedTermSet2;
				}
				Cache.Add(item);
			}
		}
		return sharedTermSet;
	}

	internal List<SharedTermSet> GetTermSets(ICollection<Guid> termSetGuids)
	{
		List<SharedTermSet> list = new List<SharedTermSet>();
		if (termSetGuids.Count == 0)
		{
			return list;
		}
		using TaxonomyCacheStatistics taxonomyCacheStatistics = new TaxonomyCacheStatistics(ItemType.TermSet);
		List<Guid> missingIdList = null;
		Cache.GetItemsFromSandboxOrCache(list, TermStore, termSetGuids, ItemType.TermSet, out missingIdList);
		if (missingIdList.Count != 0)
		{
			taxonomyCacheStatistics.IncrementCacheMisses();
			List<SharedItem> termSets = DataAccessManager.GetTermSets(missingIdList);
			foreach (SharedItem item2 in termSets)
			{
				if (item2 is SharedTermSet item)
				{
					list.Add(item);
				}
				Cache.Add(item2);
			}
		}
		else
		{
			taxonomyCacheStatistics.IncrementCacheHits();
		}
		return SortItemList(termSetGuids, list);
	}

	internal List<SharedTerm> GetTermSetWithAllTerms(SharedTermSet sharedTermSet, bool includeDeprecated, bool skipCacheSandbox)
	{
		TermSet termSet = TermSet.TryCreateTermSet(sharedTermSet, TermStore);
		List<SharedTerm> list;
		if (termSet != null)
		{
			if (skipCacheSandbox)
			{
				list = DataAccessManager.GetTermSetWithAllTerms(sharedTermSet.UniqueId, includeDeprecated, limitMembership: false);
			}
			else
			{
				List<Term> list2 = new List<Term>();
				if (!termSet.TryGetTermsRecursively(list2, includeDeprecated: false))
				{
					list = DataAccessManager.GetTermSetWithAllTerms(sharedTermSet.UniqueId, includeDeprecated, limitMembership: false);
					foreach (SharedTerm item in list)
					{
						Cache.Add(item);
					}
				}
				else
				{
					list = new List<SharedTerm>();
					foreach (Term item2 in list2)
					{
						if (!list.Contains(item2.SharedTerm))
						{
							list.Add(item2.SharedTerm);
						}
					}
				}
			}
		}
		else
		{
			list = new List<SharedTerm>();
		}
		return list;
	}

	internal List<SharedTerm> GetDescendentTerms(int termSetId, int termId)
	{
		List<SharedTerm> descendentTerms = DataAccessManager.GetDescendentTerms(termSetId, termId);
		foreach (SharedTerm item in descendentTerms)
		{
			Cache.Add(item);
		}
		return descendentTerms;
	}

	internal List<SharedTerm> SearchTermByLabel(int? termSetId, int? anchorId, string label, int? lcid, bool defaultLabelOnly, bool includeIdPath, StringMatchOption stringMatchOption, int resultCollectionSize, bool getFullPath, int? defaultLcid, bool trimUnavailable, bool trimDeprecated, bool excludeKeyword)
	{
		int resultCollectionSize2 = resultCollectionSize;
		if (trimUnavailable || excludeKeyword)
		{
			resultCollectionSize2 = checked(resultCollectionSize * 2);
		}
		if (!defaultLcid.HasValue)
		{
			defaultLcid = TermStore.DefaultLanguage;
		}
		List<int> sortedTermIds = null;
		List<SharedItem> items = DataAccessManager.SearchTermByLabel(termSetId, anchorId, label, lcid, defaultLabelOnly, includeIdPath, stringMatchOption, resultCollectionSize2, getFullPath, defaultLcid, out sortedTermIds);
		return FilterOutTerms(items, resultCollectionSize, trimUnavailable, trimDeprecated, excludeKeyword, label, sortedTermIds);
	}

	internal List<SharedTerm> SearchTermByLabel(int? termSetId, int? anchorId, string label, int? lcid, bool defaultLabelOnly, bool includeIdPath, StringMatchOption stringMatchOption, int resultCollectionSize, bool getFullPath, int? defaultLcid, bool trimUnavailable)
	{
		return SearchTermByLabel(termSetId, anchorId, label, lcid, defaultLabelOnly, includeIdPath, stringMatchOption, resultCollectionSize, getFullPath, defaultLcid, trimUnavailable, trimDeprecated: true, excludeKeyword: false);
	}

	internal List<SharedTermSet> SearchTermSetByName(string termSetName, int lcid)
	{
		List<SharedItem> list = DataAccessManager.SearchTermSetByName(termSetName, lcid);
		List<SharedTermSet> list2 = new List<SharedTermSet>();
		foreach (SharedItem item2 in list)
		{
			if (item2 is SharedTermSet item)
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	internal List<SharedTermSet> GetTermSetsByLabel(string[] labels, int? lcid)
	{
		List<SharedTermSet> list = new List<SharedTermSet>();
		List<SharedItem> termSetsByLabel = DataAccessManager.GetTermSetsByLabel(labels, lcid);
		foreach (SharedItem item in termSetsByLabel)
		{
			if (item is SharedTermSet sharedTermSet && termStore.IsAccessibleLocalTermSet(sharedTermSet))
			{
				list.Add(sharedTermSet);
			}
			Cache.Add(item);
		}
		return list;
	}

	internal List<SharedTerm> SearchTermByProperty(int? termSetId, string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable)
	{
		int resultCollectionSize2 = resultCollectionSize;
		if (trimUnavailable)
		{
			resultCollectionSize2 = checked(resultCollectionSize * 2);
		}
		List<SharedItem> items = DataAccessManager.SearchTermByProperty(termSetId, propertyName, propertyValue, stringMatchOption, resultCollectionSize2);
		return FilterOutTerms(items, resultCollectionSize2, trimUnavailable, trimDeprecated: true, excludeKeyword: false, null, null);
	}

	internal List<SharedTermSet> SearchTermSetsByProperty(int? groupId, string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize)
	{
		int resultCollectionSize2 = resultCollectionSize;
		if (!groupId.HasValue)
		{
			resultCollectionSize2 = checked(resultCollectionSize * 2);
		}
		List<SharedItem> list = DataAccessManager.SearchTermSetsByProperty(groupId, propertyName, propertyValue, stringMatchOption, resultCollectionSize2);
		List<SharedTermSet> list2 = new List<SharedTermSet>();
		List<int> list3 = null;
		if (!groupId.HasValue)
		{
			list3 = new List<int>();
		}
		foreach (SharedItem item in list)
		{
			if (item is SharedTermSet sharedTermSet && TermStore.IsAccessibleLocalTermSet(sharedTermSet))
			{
				if (list2.Count >= resultCollectionSize)
				{
					break;
				}
				list2.Add(sharedTermSet);
				Cache.Add(item);
				list3?.Add(sharedTermSet.GroupId);
			}
		}
		if (list3 != null)
		{
			foreach (SharedItem item2 in list)
			{
				if (item2 is SharedGroup sharedGroup && list3.Contains(sharedGroup.Id))
				{
					Cache.Add(item2);
				}
			}
		}
		return list2;
	}

	internal SharedTermSet LoadTermSet(Guid termStoreId, string data, SPWeb contextWeb)
	{
		SharedTermStore persistedStore;
		List<SharedItem> list = DataAccessManager.Load(data, out persistedStore);
		TermStore.UpdateStoreFromPersistedData(termStoreId, persistedStore);
		SharedTermSet sharedTermSet = null;
		foreach (SharedItem item in list)
		{
			item.SetLoadedFromPersistedData();
			if (sharedTermSet == null)
			{
				sharedTermSet = item as SharedTermSet;
			}
			Cache.Add(item, contextWeb.ID);
		}
		if (sharedTermSet == null)
		{
			throw new InvalidDataException();
		}
		return sharedTermSet;
	}

	internal SharedGroup GetGroup(Guid groupGuid)
	{
		using TaxonomyCacheStatistics taxonomyCacheStatistics = new TaxonomyCacheStatistics(ItemType.Group);
		SharedGroup itemFromSandboxOrCache = Cache.GetItemFromSandboxOrCache<SharedGroup>(TermStore, groupGuid, ItemType.Group);
		if (itemFromSandboxOrCache != null)
		{
			taxonomyCacheStatistics.IncrementCacheHits();
			return itemFromSandboxOrCache;
		}
		taxonomyCacheStatistics.IncrementCacheMisses();
		itemFromSandboxOrCache = DataAccessManager.GetGroup(groupGuid);
		if (itemFromSandboxOrCache != null)
		{
			Cache.Add(itemFromSandboxOrCache);
		}
		return itemFromSandboxOrCache;
	}

	internal SharedGroup GetGroup(int groupId)
	{
		using TaxonomyCacheStatistics taxonomyCacheStatistics = new TaxonomyCacheStatistics(ItemType.Group);
		SharedGroup itemFromSandboxOrCache = Cache.GetItemFromSandboxOrCache<SharedGroup>(TermStore, groupId, ItemType.Group);
		if (itemFromSandboxOrCache != null)
		{
			taxonomyCacheStatistics.IncrementCacheHits();
			return itemFromSandboxOrCache;
		}
		taxonomyCacheStatistics.IncrementCacheMisses();
		itemFromSandboxOrCache = DataAccessManager.GetGroup(groupId);
		if (itemFromSandboxOrCache != null)
		{
			Cache.Add(itemFromSandboxOrCache);
		}
		return itemFromSandboxOrCache;
	}

	internal List<SharedGroup> GetGroups(List<int> groupIds)
	{
		CommonUtilities.ConfirmNotNull(groupIds, "groupIds");
		List<SharedGroup> list = new List<SharedGroup>();
		if (groupIds.Count == 0)
		{
			return list;
		}
		using TaxonomyCacheStatistics taxonomyCacheStatistics = new TaxonomyCacheStatistics(ItemType.Group);
		List<int> missingIdList = null;
		Cache.GetItemsFromSandboxOrCache(list, TermStore, groupIds, ItemType.Group, out missingIdList);
		if (missingIdList.Count == 0)
		{
			taxonomyCacheStatistics.IncrementCacheHits();
			return list;
		}
		taxonomyCacheStatistics.IncrementCacheMisses();
		List<SharedGroup> groups = DataAccessManager.GetGroups(missingIdList);
		foreach (SharedGroup item in groups)
		{
			list.Add(item);
			Cache.Add(item);
		}
		return list;
	}

	internal bool IsTermAvailableInAtLeastOneTermSet(SharedTerm sharedTerm)
	{
		bool result = true;
		bool flag = false;
		foreach (SharedTermMembership value in sharedTerm.Memberships.Values)
		{
			SharedTermSet termSet = GetTermSet(value.TermSetId);
			if (termSet != null)
			{
				if (value.IsAvailableForTagging && termSet.IsAvailableForTagging)
				{
					flag = true;
					break;
				}
			}
			else
			{
				ULS.SendTraceTag(829977202u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Expected to see a termset ID with {0}, but didn't find it", value.TermSetId);
			}
		}
		if (!flag)
		{
			result = false;
		}
		return result;
	}

	internal SharedTermStore GetTermStore(out bool partitionCreated)
	{
		partitionCreated = false;
		return GetTermStore(addOfflineWhileFetching: true, forceRefetchIfOffline: false, out partitionCreated);
	}

	internal SharedTermStore GetTermStore(bool addOfflineWhileFetching, bool forceRefetchIfOffline, out bool partitionCreated)
	{
		partitionCreated = false;
		TaxonomyCache cache = Cache;
		SharedTermStore termStoreData = cache.GetTermStoreData(TermStore.PartitionId);
		bool flag = false;
		if (termStoreData == null)
		{
			flag = true;
		}
		else if (cache is ForegroundFlushingTaxonomyCache && (termStoreData.LoadedFromPersistedData || !termStoreData.IsInitialized))
		{
			MetadataWebServiceApplicationProxy sharedServiceProxy = termStore.SharedServiceProxy;
			if (forceRefetchIfOffline)
			{
				ULS.SendTraceTag(8729953u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Reattempting GetTermStoreData() for offline term store because forceRefetchIfOffline=true.  Proxy Name = \"{0}\"", ((SPPersistedObject)sharedServiceProxy).Name);
				flag = true;
			}
			else if (sharedServiceProxy.ShouldReattemptOfflineTermStore())
			{
				ULS.SendTraceTag(8729954u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Reattempting GetTermStoreData() for offline term store because enough time has elapsed.  Proxy Name = \"{0}\"", ((SPPersistedObject)sharedServiceProxy).Name);
				flag = true;
			}
		}
		if (flag)
		{
			if (addOfflineWhileFetching)
			{
				termStoreData = SharedTermStore.CreateUninitializedTermStore(TermStore.PartitionId, isUserDeniedAccess: false, string.Empty, doLogEvent: false);
				Cache.AddTermStoreData(TermStore.PartitionId, termStoreData);
			}
			termStoreData = dataAccessManager.GetTermStoreData(TermStore.SharedServiceProxy, Cache, out partitionCreated);
			Cache.AddTermStoreData(TermStore.PartitionId, termStoreData);
		}
		return termStoreData;
	}

	private List<SharedTerm> FilterOutTerms(List<SharedItem> items, int resultCollectionSize, bool trimUnavailable, bool trimDeprecated, bool excludeKeyword, string startsWith, List<int> sortedTermIds)
	{
		List<SharedTerm> list = new List<SharedTerm>();
		int num = 0;
		List<SharedItem> list2 = items;
		if (sortedTermIds != null && startsWith != null)
		{
			Dictionary<int, SharedTerm> dictionary = new Dictionary<int, SharedTerm>();
			list2 = new List<SharedItem>();
			foreach (SharedItem item in items)
			{
				if (item is SharedTerm sharedTerm)
				{
					dictionary[sharedTerm.Id] = sharedTerm;
				}
			}
			foreach (int sortedTermId in sortedTermIds)
			{
				if (dictionary.ContainsKey(sortedTermId))
				{
					list2.Add(dictionary[sortedTermId]);
					dictionary.Remove(sortedTermId);
				}
			}
		}
		foreach (SharedItem item2 in list2)
		{
			if (num >= resultCollectionSize)
			{
				break;
			}
			if (item2 is SharedTerm sharedTerm2)
			{
				bool flag = true;
				if (trimUnavailable)
				{
					flag = IsTermAvailableInAtLeastOneTermSet(sharedTerm2);
				}
				if (flag && trimDeprecated)
				{
					flag = !sharedTerm2.IsDeprecated;
				}
				if (flag && excludeKeyword)
				{
					flag = !IsTermKeyword(sharedTerm2);
				}
				if (flag)
				{
					list.Add(sharedTerm2);
					num = checked(num + 1);
				}
			}
			Cache.Add(item2);
		}
		return list;
	}

	private bool IsTermKeyword(SharedTerm sharedTerm)
	{
		bool result = false;
		foreach (SharedTermMembership value in sharedTerm.Memberships.Values)
		{
			SharedTermSet termSet = GetTermSet(value.TermSetId);
			if (termSet != null)
			{
				if (termSet.Type == TermSetType.Keyword)
				{
					result = true;
					break;
				}
			}
			else
			{
				ULS.SendTraceTag(1650668388u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Expected to see a termset ID with {0}, but didn't find it", value.TermSetId);
			}
		}
		return result;
	}

	private static List<I> SortItemList<I>(ICollection<Guid> idList, ICollection<I> itemList) where I : SharedItem
	{
		List<I> list = new List<I>();
		Dictionary<Guid, I> dictionary = new Dictionary<Guid, I>();
		foreach (I item in itemList)
		{
			I current = item;
			if (dictionary.ContainsKey(current.UniqueId))
			{
				continue;
			}
			dictionary.Add(current.UniqueId, current);
			foreach (Guid mergedUniqueId in current.MergedUniqueIds)
			{
				dictionary.Add(mergedUniqueId, current);
			}
		}
		foreach (Guid id in idList)
		{
			if (dictionary.ContainsKey(id))
			{
				list.Add(dictionary[id]);
			}
		}
		return list;
	}

	private static List<I> SortItemList<I>(ICollection<int> idList, ICollection<I> itemList) where I : SharedItem
	{
		List<I> list = new List<I>();
		Dictionary<int, I> dictionary = new Dictionary<int, I>();
		foreach (I item in itemList)
		{
			I current = item;
			dictionary.Add(current.Id, current);
		}
		foreach (int id in idList)
		{
			if (dictionary.ContainsKey(id))
			{
				list.Add(dictionary[id]);
			}
		}
		return list;
	}
}
