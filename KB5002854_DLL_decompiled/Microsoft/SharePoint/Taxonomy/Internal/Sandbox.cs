using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal sealed class Sandbox
{
	private class SandboxItemKey : Tuple<Guid, ItemType>
	{
		public SandboxItemKey(Guid itemId, ItemType itemType)
			: base(itemId, itemType)
		{
		}

		public SandboxItemKey(TaxonomyItem taxonomyItem)
			: this(taxonomyItem.Id, taxonomyItem.ItemType)
		{
		}
	}

	internal const string ElementNamePartition = "Partition";

	internal const string AttributeId = "Id";

	private DataAccessManager dataAccessManager;

	private StringBuilder sandboxItemsXml;

	private XmlWriter xmlWriter;

	private Dictionary<SandboxItemKey, SandboxItem> sandboxItems = new Dictionary<SandboxItemKey, SandboxItem>();

	private TermStoreSandboxItem termStoreSandboxItem;

	private Dictionary<int, SandboxItem> termIdLookup = new Dictionary<int, SandboxItem>();

	private Dictionary<int, SandboxItem> termSetIdLookup = new Dictionary<int, SandboxItem>();

	private Dictionary<int, SandboxItem> groupIdLookup = new Dictionary<int, SandboxItem>();

	private List<int> deletedTermSetIdList;

	private Dictionary<int, Guid> termSetIdMap = new Dictionary<int, Guid>();

	private TermStore termStore;

	internal TermStore TermStore => termStore;

	private List<int> DeletedTermSetIdList
	{
		get
		{
			if (deletedTermSetIdList == null)
			{
				deletedTermSetIdList = new List<int>();
			}
			return deletedTermSetIdList;
		}
	}

	internal bool HasAnyItems
	{
		get
		{
			if (sandboxItems == null || sandboxItems.Count <= 0)
			{
				return termStoreSandboxItem != null;
			}
			return true;
		}
	}

	private Sandbox()
	{
	}

	internal Sandbox(TermStore termStore, DataAccessManager dataAccessManager)
	{
		this.termStore = termStore;
		this.dataAccessManager = dataAccessManager;
		InitializeSandboxItemsXml();
	}

	internal SandboxItem AddItem(TaxonomyItem item, bool isNew)
	{
		ULS.SendTraceTag(845509732u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Adding a TaxonomyItem to the sandbox");
		SharedItem sharedItem = item.SharedItem;
		SandboxItem sandboxItem = new SandboxItem(this, sharedItem, isNew);
		sandboxItems[new SandboxItemKey(item)] = sandboxItem;
		CreateLookupById(sandboxItem);
		item.ReplaceSharedItem(sandboxItem);
		ULS.SendTraceTag(845509733u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Added a TaxonomyItem to the sandbox");
		return sandboxItem;
	}

	internal TermStoreSandboxItem AddItem(TermStore currentTermStore)
	{
		ULS.SendTraceTag(930640737u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Adding a TermStore to the sandbox");
		termStoreSandboxItem = new TermStoreSandboxItem(currentTermStore.SharedTermStore);
		currentTermStore.ReplaceSharedTermStore(termStoreSandboxItem);
		ULS.SendTraceTag(930640738u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Added a TermStore to the sandbox");
		return termStoreSandboxItem;
	}

	internal void CommitSandbox()
	{
		ULS.SendTraceTag(845509736u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin committing sandbox");
		if (HasAnyItems)
		{
			string data = GenerateFullSandboxItemsXml();
			bool doRefreshCache = false;
			try
			{
				dataAccessManager.Write(data);
				doRefreshCache = true;
			}
			finally
			{
				ClearSandbox(doRefreshCache);
			}
		}
		else
		{
			ULS.SendTraceTag(804616u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Skip because there is no item in the sandbox yet.");
		}
		ULS.SendTraceTag(845509737u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Committed sandbox successfully.");
	}

	internal bool ContainsTermStore()
	{
		return termStoreSandboxItem != null;
	}

	internal void FlushSandboxItem(SandboxItem sandboxItem)
	{
		string text = sandboxItem.SharedItem.Id.ToString(CultureInfo.InvariantCulture);
		ULS.SendTraceTag(845509738u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Flushing add, copy, and/or move operations for sandbox item.  ID: '{0}' OperationType: '{1}'", text.ToString(), sandboxItem.OperationType.ToString());
		if ((sandboxItem.OperationType & SandboxOperationType.Add) == SandboxOperationType.Add || (sandboxItem.OperationType & SandboxOperationType.Copy) == SandboxOperationType.Copy || (sandboxItem.OperationType & SandboxOperationType.Edit) == SandboxOperationType.Edit || (sandboxItem.OperationType & SandboxOperationType.Move) == SandboxOperationType.Move || (sandboxItem.OperationType & SandboxOperationType.Merge) == SandboxOperationType.Merge || (sandboxItem.OperationType & SandboxOperationType.Delete) == SandboxOperationType.Delete)
		{
			SandboxXmlGenerator.GetXml(sandboxItem, termStore, xmlWriter);
			xmlWriter.Flush();
			sandboxItem.RefreshOriginalSharedItem();
			SandboxOperationType sandboxOperationType = SandboxOperationType.Add | SandboxOperationType.Edit | SandboxOperationType.Delete | SandboxOperationType.Move | SandboxOperationType.Copy | SandboxOperationType.Merge;
			sandboxItem.OperationType &= (SandboxOperationType)(0xFFFFFFFFu ^ (uint)sandboxOperationType);
			ULS.SendTraceTag(845509739u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Flushed sandbox item.  ID: '{0}'", text);
		}
		else
		{
			ULS.SendTraceTag(845509740u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Skipped flushing sandbox item because not an Add/Copy/Move operation.  ID: '{0}'", text);
		}
	}

	internal bool TryGetItem(Guid itemId, ItemType itemType, out SandboxItem sandBoxItem)
	{
		return sandboxItems.TryGetValue(new SandboxItemKey(itemId, itemType), out sandBoxItem);
	}

	internal bool TryGetItem(TaxonomyItem taxonomyItem, out SandboxItem sandBoxItem)
	{
		return sandboxItems.TryGetValue(new SandboxItemKey(taxonomyItem), out sandBoxItem);
	}

	internal TermStoreSandboxItem GetTermStoreItem()
	{
		return termStoreSandboxItem;
	}

	internal SandboxItem GetItem(int id, ItemType itemType)
	{
		SandboxItem result = null;
		switch (itemType)
		{
		case ItemType.Term:
			if (termIdLookup.ContainsKey(id))
			{
				result = termIdLookup[id];
			}
			break;
		case ItemType.TermSet:
			if (termSetIdLookup.ContainsKey(id))
			{
				result = termSetIdLookup[id];
			}
			break;
		case ItemType.Group:
			if (groupIdLookup.ContainsKey(id))
			{
				result = groupIdLookup[id];
			}
			break;
		}
		return result;
	}

	internal void RollbackSandbox()
	{
		ULS.SendTraceTag(845509741u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Rolling back sandbox");
		ClearSandbox(doRefreshCache: false);
		ULS.SendTraceTag(845509742u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Rolled back sandbox");
	}

	internal void AddDeletedTermSetId(int termSetId)
	{
		if (!DeletedTermSetIdList.Contains(termSetId))
		{
			DeletedTermSetIdList.Add(termSetId);
		}
	}

	internal void AddTermSetIdMapping(int internalId, Guid uniqueId)
	{
		termSetIdMap[internalId] = uniqueId;
	}

	internal Guid GetTermSetUniqueId(int internalId)
	{
		if (!termSetIdMap.TryGetValue(internalId, out var value))
		{
			return Guid.Empty;
		}
		return value;
	}

	private void ClearRelatedCacheItems()
	{
		ULS.SendTraceTag(845509743u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Clearing sandbox related items from cache.");
		TaxonomyCache cache = termStore.Cache;
		foreach (SandboxItem value in sandboxItems.Values)
		{
			cache.RemoveItem(value.SharedItem);
		}
		if (termStoreSandboxItem != null)
		{
			cache.FlushTermStoreData(termStore.PartitionId);
			termStore.ReplaceSharedTermStore(null);
		}
		ULS.SendTraceTag(845509744u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Cleared sandbox related items from cache.");
	}

	private void ClearSandbox(bool doRefreshCache)
	{
		ClearSandboxItemsXml();
		ULS.SendTraceTag(845509745u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Clearing items from sandbox.");
		if (doRefreshCache)
		{
			ClearRelatedCacheItems();
		}
		List<Guid> list = new List<Guid>();
		List<Guid> list2 = new List<Guid>();
		List<SharedItem> list3 = new List<SharedItem>(sandboxItems.Count);
		foreach (SandboxItem value in sandboxItems.Values)
		{
			SharedItem sharedItem = value.SharedItem;
			switch (sharedItem.ItemType)
			{
			case ItemType.Term:
				list.Add(sharedItem.UniqueId);
				break;
			case ItemType.TermSet:
				list2.Add(sharedItem.UniqueId);
				break;
			}
			list3.Add(sharedItem);
		}
		sandboxItems.Clear();
		groupIdLookup.Clear();
		termSetIdLookup.Clear();
		termIdLookup.Clear();
		termStoreSandboxItem = null;
		termSetIdMap.Clear();
		if (doRefreshCache)
		{
			RefreshRelatedCacheItems(list, list2);
		}
		RefreshItemMap(list3);
		ULS.SendTraceTag(845509746u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Cleared items from sandbox.");
	}

	private void ClearSandboxItemsXml()
	{
		sandboxItemsXml = null;
		xmlWriter.Close();
		xmlWriter = null;
		InitializeSandboxItemsXml();
	}

	private void InitializeSandboxItemsXml()
	{
		if (sandboxItemsXml == null)
		{
			sandboxItemsXml = new StringBuilder();
			if (xmlWriter != null)
			{
				xmlWriter.Close();
			}
			xmlWriter = XmlWriter.Create(sandboxItemsXml);
			xmlWriter.WriteStartElement("Root");
			xmlWriter.WriteStartElement("Partition");
			xmlWriter.WriteAttributeString("Id", XmlConvert.ToString(termStore.PartitionId));
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
		}
	}

	private void RefreshItemMap(List<SharedItem> itemsToRefresh)
	{
		ULS.SendTraceTag(845509747u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Refreshing wrapped shared items for items in sandbox that have been committed");
		List<Guid> list = (from x in itemsToRefresh
			where x.ItemType == ItemType.Term
			select x.UniqueId).ToList();
		Dictionary<Guid, SharedTerm> dictionary = new Dictionary<Guid, SharedTerm>(itemsToRefresh.Count);
		if (list.Count > 0)
		{
			List<SharedTerm> terms = termStore.ObjectManager.GetTerms(list);
			foreach (SharedTerm item in terms)
			{
				if (item != null)
				{
					dictionary[item.UniqueId] = item;
				}
			}
		}
		foreach (SharedItem item2 in itemsToRefresh)
		{
			switch (item2.ItemType)
			{
			case ItemType.Term:
			{
				SharedTerm value = null;
				dictionary.TryGetValue(item2.UniqueId, out value);
				if (value != null)
				{
					HashSet<Guid> hashSet = new HashSet<Guid>();
					foreach (int key in value.Memberships.Keys)
					{
						SharedTermSet termSet = termStore.ObjectManager.GetTermSet(key);
						if (termStore.ItemMap.TryGetTerm(value, termSet, out var term))
						{
							hashSet.Add(termSet.UniqueId);
							term.ReplaceSharedItem(value);
							term.ReplaceSharedTermSet(termSet);
						}
					}
					termStore.ItemMap.InvalidateExtraTermMemberships(value, hashSet);
				}
				else
				{
					termStore.ItemMap.InvalidateItem(item2);
				}
				break;
			}
			case ItemType.TermSet:
			{
				SharedTermSet termSet2 = termStore.ObjectManager.GetTermSet(item2.UniqueId);
				if (termStore.ItemMap.TryGetTermSet((SharedTermSet)item2, out var termSet3))
				{
					if (termSet2 != null)
					{
						termSet3.ReplaceSharedItem(termSet2);
					}
					else
					{
						termStore.ItemMap.InvalidateItem(item2);
					}
				}
				break;
			}
			case ItemType.Group:
			{
				SharedGroup sharedGroup = termStore.ObjectManager.GetGroup(item2.UniqueId);
				if (termStore.ItemMap.TryGetGroup((SharedGroup)item2, out var group))
				{
					if (sharedGroup != null)
					{
						group.ReplaceSharedItem(sharedGroup);
					}
					else
					{
						termStore.ItemMap.InvalidateItem(item2);
					}
				}
				break;
			}
			}
		}
		ULS.SendTraceTag(845509748u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Refreshed wrapped shared items for items in sandbox that have been committed");
	}

	private void RefreshRelatedCacheItems(List<Guid> termIds, List<Guid> termSetIds)
	{
		ULS.SendTraceTag(845509749u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Refreshing sandbox related items in cache.");
		termStore.EnsureTermStoreInitialized();
		termStore.ObjectManager.GetTerms(termIds);
		termStore.ObjectManager.GetTermSets(termSetIds);
		ULS.SendTraceTag(845509750u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Refreshed sandbox related items in cache.");
	}

	private void CreateLookupById(SandboxItem sandboxItem)
	{
		if (sandboxItem.SharedItem is SharedTerm)
		{
			termIdLookup.Add(sandboxItem.SharedItem.Id, sandboxItem);
		}
		else if (sandboxItem.SharedItem is SharedTermSet)
		{
			termSetIdLookup.Add(sandboxItem.SharedItem.Id, sandboxItem);
		}
		else if (sandboxItem.SharedItem is SharedGroup)
		{
			groupIdLookup.Add(sandboxItem.SharedItem.Id, sandboxItem);
		}
	}

	private string GenerateFullSandboxItemsXml()
	{
		ULS.SendTraceTag(845509751u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Generating full XML for sandbox commit.");
		foreach (SandboxItem value in sandboxItems.Values)
		{
			SandboxXmlGenerator.GetXml(value, termStore, xmlWriter);
		}
		if (termStoreSandboxItem != null)
		{
			SandboxXmlGenerator.GetTermStoreXml(termStoreSandboxItem, termStore, xmlWriter);
		}
		xmlWriter.WriteEndElement();
		xmlWriter.Flush();
		string result = sandboxItemsXml.ToString();
		ULS.SendTraceTag(845509752u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Generated full XML for sandbox commit.");
		return result;
	}
}
