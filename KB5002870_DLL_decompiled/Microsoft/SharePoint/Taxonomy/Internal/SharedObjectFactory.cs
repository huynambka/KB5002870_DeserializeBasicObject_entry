using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SharedObjectFactory
{
	private const int BlankTermSetItemId = 0;

	private List<int> sharedTermOrder = new List<int>();

	private Dictionary<int, SharedGroup> sharedGroups;

	private Dictionary<int, SharedTerm> sharedTerms;

	private Dictionary<int, SharedTermSet> sharedTermSets;

	private List<ChangedItem> changedItems;

	private List<DictionaryEntry> changesForSyncList;

	internal List<SharedGroup> SharedGroupList => new List<SharedGroup>(SharedGroups.Values);

	internal List<SharedItem> SharedObjects
	{
		get
		{
			List<SharedItem> list = new List<SharedItem>();
			foreach (SharedGroup value in SharedGroups.Values)
			{
				list.Add(value);
			}
			foreach (SharedTermSet value2 in SharedTermSets.Values)
			{
				list.Add(value2);
			}
			foreach (SharedTerm value3 in SharedTerms.Values)
			{
				list.Add(value3);
			}
			return list;
		}
	}

	internal List<SharedTerm> SharedTermList => new List<SharedTerm>(SharedTerms.Values);

	internal List<SharedTermSet> SharedTermSetList => new List<SharedTermSet>(SharedTermSets.Values);

	internal List<ChangedItem> ChangedItemList
	{
		get
		{
			if (changedItems == null)
			{
				changedItems = new List<ChangedItem>();
			}
			return changedItems;
		}
	}

	internal List<DictionaryEntry> ChangesForSyncList
	{
		get
		{
			if (changesForSyncList == null)
			{
				changesForSyncList = new List<DictionaryEntry>();
			}
			return changesForSyncList;
		}
	}

	internal Dictionary<int, SharedGroup> SharedGroups
	{
		get
		{
			if (sharedGroups == null)
			{
				sharedGroups = new Dictionary<int, SharedGroup>();
			}
			return sharedGroups;
		}
	}

	internal Dictionary<int, SharedTermSet> SharedTermSets
	{
		get
		{
			if (sharedTermSets == null)
			{
				sharedTermSets = new Dictionary<int, SharedTermSet>();
			}
			return sharedTermSets;
		}
	}

	internal Dictionary<int, SharedTerm> SharedTerms
	{
		get
		{
			if (sharedTerms == null)
			{
				sharedTerms = new Dictionary<int, SharedTerm>();
			}
			return sharedTerms;
		}
	}

	internal List<int> SharedTermOrder => sharedTermOrder;

	internal SharedObjectFactory()
	{
	}

	internal void Process(IDataReader dataReader)
	{
		ProcessGroup(dataReader);
		ProcessTermSet(dataReader);
		ProcessTerm(dataReader);
	}

	internal void ProcessGroup(IDataReader dataReader)
	{
		string localName = dataReader.LocalName;
		SharedGroup sharedGroup = null;
		if (localName.Equals("G", StringComparison.OrdinalIgnoreCase))
		{
			sharedGroup = new SharedGroup(dataReader);
			SharedGroups.Add(sharedGroup.Id, sharedGroup);
		}
		else if (localName.Equals("P", StringComparison.OrdinalIgnoreCase))
		{
			int key = dataReader.GetInt("a1");
			sharedGroup = SharedGroups[key];
			if (sharedGroup.Type == GroupType.SiteCollectionGroup)
			{
				sharedGroup.DeferDeserializePermission(dataReader);
			}
			else
			{
				sharedGroup.DeserializePermission(dataReader);
			}
		}
		else if (localName.Equals("GTSIds", StringComparison.OrdinalIgnoreCase))
		{
			int key2 = dataReader.GetInt("a1");
			sharedGroup = SharedGroups[key2];
			sharedGroup.DeserializeTermSetIds(dataReader);
		}
	}

	internal void ProcessTerm(IDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		string localName = dataReader.LocalName;
		SharedTerm sharedTerm = null;
		if (localName.Equals("T", StringComparison.OrdinalIgnoreCase))
		{
			sharedTerm = new SharedTerm(dataReader);
			SharedTerms.Add(sharedTerm.Id, sharedTerm);
		}
		else if (localName.Equals("TL", StringComparison.OrdinalIgnoreCase))
		{
			int num = dataReader.GetInt("a34");
			sharedTerm = SharedTerms[num];
			sharedTerm.DeserializeLabel(dataReader);
			sharedTermOrder.Add(num);
		}
		else if (localName.Equals("TD", StringComparison.OrdinalIgnoreCase))
		{
			int num = dataReader.GetInt("a34");
			sharedTerm = SharedTerms[num];
			sharedTerm.DeserializeDescription(dataReader);
		}
		else if (localName.Equals("TM", StringComparison.OrdinalIgnoreCase))
		{
			int num = dataReader.GetInt("a34");
			sharedTerm = SharedTerms[num];
			sharedTerm.DeserializeMembership(dataReader);
		}
		else if (localName.Equals("CT", StringComparison.OrdinalIgnoreCase))
		{
			int num = dataReader.GetInt("a25");
			sharedTerm = SharedTerms[num];
			sharedTerm.DeserializeChildTerm(dataReader);
		}
		else if (localName.Equals("TP", StringComparison.OrdinalIgnoreCase))
		{
			int num = dataReader.GetInt("a34");
			if (num != 0)
			{
				sharedTerm = SharedTerms[num];
				sharedTerm.DeserializeCustomProperties(dataReader);
			}
		}
	}

	internal void ProcessTermSet(IDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		string localName = dataReader.LocalName;
		SharedTermSet sharedTermSet = null;
		if (localName.Equals("TS", StringComparison.OrdinalIgnoreCase))
		{
			sharedTermSet = new SharedTermSet(dataReader);
			SharedTermSets.Add(sharedTermSet.Id, sharedTermSet);
		}
		else if (localName.Equals("RT", StringComparison.OrdinalIgnoreCase))
		{
			int key = dataReader.GetInt("a24");
			sharedTermSet = SharedTermSets[key];
			sharedTermSet.DeserializeRootTerms(dataReader);
		}
		else if (localName.Equals("TP", StringComparison.OrdinalIgnoreCase) && dataReader.TryGetInt("a34", 0) == 0)
		{
			int key = dataReader.GetInt("a24");
			sharedTermSet = SharedTermSets[key];
			sharedTermSet.DeserializeCustomProperties(dataReader);
		}
	}

	internal bool ProcessChange(IDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		string localName = dataReader.LocalName;
		bool result = false;
		if (localName.Equals("CL", StringComparison.OrdinalIgnoreCase))
		{
			switch ((ChangedItemType)dataReader.GetInt("a52"))
			{
			case ChangedItemType.Term:
				ChangedItemList.Add(new ChangedTerm(dataReader));
				break;
			case ChangedItemType.TermSet:
				ChangedItemList.Add(new ChangedTermSet(dataReader));
				break;
			case ChangedItemType.Group:
				ChangedItemList.Add(new ChangedGroup(dataReader));
				break;
			case ChangedItemType.TermStore:
				ChangedItemList.Add(new ChangedTermStore(dataReader));
				break;
			case ChangedItemType.Site:
				ChangedItemList.Add(new ChangedSite(dataReader));
				break;
			}
			result = true;
		}
		return result;
	}

	internal bool ProcessChangesForSyncList(IDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		_ = dataReader.LocalName;
		bool flag = false;
		ChangedItemType changedItemType = (ChangedItemType)dataReader.GetInt("a52");
		DictionaryEntry item = default(DictionaryEntry);
		switch (changedItemType)
		{
		case ChangedItemType.Term:
			item.Value = new ChangedTerm(dataReader);
			break;
		case ChangedItemType.TermSet:
			item.Value = new ChangedTermSet(dataReader);
			break;
		case ChangedItemType.Group:
			item.Value = new ChangedGroup(dataReader);
			break;
		case ChangedItemType.TermStore:
			item.Value = new ChangedTermStore(dataReader);
			break;
		case ChangedItemType.Site:
			item.Value = new ChangedSite(dataReader);
			break;
		}
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Append(dataReader.GetString("a0"));
		}
		catch (KeyNotFoundException)
		{
			stringBuilder.Append(Guid.Empty);
		}
		stringBuilder.Append("|");
		try
		{
			stringBuilder.Append(dataReader.GetString("a60"));
		}
		catch (KeyNotFoundException)
		{
			stringBuilder.Append(Guid.Empty);
		}
		stringBuilder.Append("|");
		try
		{
			stringBuilder.Append(dataReader.GetString("a24"));
		}
		catch (KeyNotFoundException)
		{
			stringBuilder.Append(Guid.Empty);
		}
		stringBuilder.Append("|");
		stringBuilder.Append(dataReader.GetString("a62"));
		item.Key = stringBuilder.ToString();
		ChangesForSyncList.Add(item);
		return true;
	}
}
