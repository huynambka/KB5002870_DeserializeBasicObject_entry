using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal abstract class TaxonomyCache
{
	private Guid sharedServiceId;

	internal static readonly UpdateToken UnknownStateUpdateToken = UpdateToken.CreateUnique();

	internal Guid SharedServiceId => sharedServiceId;

	internal abstract SiteAndTermToWssIdCache WssIdCache { get; }

	protected TaxonomyCache(Guid sharedServiceId)
	{
		this.sharedServiceId = sharedServiceId;
	}

	internal void Add(SharedItem item)
	{
		Add(item, forceAdd: false);
	}

	internal void Add(SharedItem item, Guid contextWebId)
	{
		Add(item, forceAdd: false, contextWebId);
	}

	internal void Add(SharedItem item, bool forceAdd)
	{
		Add(item, forceAdd, Guid.Empty);
	}

	internal abstract void Add(SharedItem item, bool forceAdd, Guid contextWebId);

	internal abstract void Flush();

	internal abstract void Flush(Guid partitionId);

	internal abstract void Register(ICombinableCache cacheObject);

	internal abstract void MaintainCacheByUsage();

	internal abstract void RemoveItem(SharedItem item);

	internal abstract T GetItemFromSandboxOrCache<T>(TermStore termStore, int itemInternalId, ItemType itemType) where T : SharedItem;

	internal abstract T GetItemFromSandboxOrCache<T>(TermStore termStore, Guid itemUniqueId, ItemType itemType) where T : SharedItem;

	internal abstract void GetItemsFromSandboxOrCache<T>(List<T> itemList, TermStore termStore, ICollection<int> inputIdList, ItemType sharedItemType, out List<int> missingIdList) where T : SharedItem;

	internal abstract void GetItemsFromSandboxOrCache<T>(List<T> itemList, TermStore termStore, ICollection<Guid> inputIdList, ItemType sharedItemType, out List<Guid> missingIdList) where T : SharedItem;

	internal abstract UpdateToken GetUpdateTokenForTermSet(Guid partitionId, Guid termSetId);

	internal abstract SharedTermStore GetTermStoreData(Guid partitionId);

	internal abstract void FlushTermStoreData(Guid partitionId);

	internal abstract void AddTermStoreData(Guid partitionId, SharedTermStore sharedTermStore);

	internal abstract void CheckDatabaseChangeLog(Guid? contentDatabaseId);

	internal abstract void ProcessForegroundChecks(Guid contentDatabaseId);

	internal abstract void ProcessBackgroundChecks();

	internal abstract void SetGlobalServiceOnlineState(bool value, Guid? contentDatabaseId, Exception exception);
}
