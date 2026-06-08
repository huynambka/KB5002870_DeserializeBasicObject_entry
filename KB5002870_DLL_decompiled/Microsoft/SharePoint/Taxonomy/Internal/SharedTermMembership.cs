using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SharedTermMembership
{
	private bool inCache;

	private ConcurrentDictionary<int, List<Guid>> sortedChildUniqueIds;

	private List<int> childTermIds;

	private bool isAvailableForTagging;

	private bool isSource;

	private string customSortOrder;

	private int parentTermId;

	private string idPath;

	private int termId;

	private int termSetId;

	private Dictionary<string, string> localCustomProperties;

	private int pinSourceTermSetId;

	internal bool InCache
	{
		get
		{
			return inCache;
		}
		set
		{
			inCache = value;
		}
	}

	internal List<int> ChildTermIds
	{
		get
		{
			if (childTermIds == null)
			{
				childTermIds = new List<int>();
			}
			return childTermIds;
		}
	}

	internal bool IsAvailableForTagging
	{
		get
		{
			return isAvailableForTagging;
		}
		set
		{
			EnsureItemNotInCache();
			isAvailableForTagging = value;
		}
	}

	internal bool IsSource
	{
		get
		{
			return isSource;
		}
		set
		{
			EnsureItemNotInCache();
			isSource = value;
		}
	}

	internal string CustomSortOrder
	{
		get
		{
			return customSortOrder;
		}
		set
		{
			EnsureItemNotInCache();
			customSortOrder = value;
			SortedChildUniqueIds.Clear();
		}
	}

	internal ConcurrentDictionary<int, List<Guid>> SortedChildUniqueIds
	{
		get
		{
			if (sortedChildUniqueIds == null)
			{
				sortedChildUniqueIds = new ConcurrentDictionary<int, List<Guid>>();
			}
			return sortedChildUniqueIds;
		}
	}

	internal int ParentTermId
	{
		get
		{
			return parentTermId;
		}
		set
		{
			EnsureItemNotInCache();
			parentTermId = value;
		}
	}

	internal int PinSourceTermSetId
	{
		get
		{
			return pinSourceTermSetId;
		}
		set
		{
			EnsureItemNotInCache();
			pinSourceTermSetId = value;
		}
	}

	internal string IdPath => idPath;

	internal int TermId => termId;

	internal int TermSetId => termSetId;

	internal Dictionary<string, string> LocalCustomProperties
	{
		get
		{
			if (localCustomProperties == null)
			{
				localCustomProperties = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			}
			return localCustomProperties;
		}
	}

	internal SharedTermMembership(IDataReader reader)
	{
		CommonUtilities.ConfirmNotNull(reader, "reader");
		termSetId = reader.GetInt("a24");
		termId = reader.GetInt("a34");
		idPath = reader.GetString("a39");
		if (!reader.IsNull("a25"))
		{
			parentTermId = reader.GetInt("a25");
		}
		isAvailableForTagging = reader.GetBoolean("a17");
		if (!reader.IsNull("a67"))
		{
			customSortOrder = reader.GetString("a67");
		}
		isSource = reader.GetBoolean("a26");
		if (!reader.IsNull("a74"))
		{
			pinSourceTermSetId = reader.GetInt("a74");
		}
	}

	private void EnsureItemNotInCache()
	{
		if (InCache)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorTryingToEditReadOnlyItem"));
		}
	}

	internal SharedTermMembership(int parentTermSetId, int parentTermId, int termId, string idPath, bool isAvailableForTagging, string customSortOrder, bool isSource, List<int> childTermIdList, ConcurrentDictionary<int, List<Guid>> sortedChildUniqueIdTable, Dictionary<string, string> customPropertyOverrides)
		: this(parentTermSetId, parentTermId, termId, idPath, isAvailableForTagging, customSortOrder, isSource, childTermIdList, sortedChildUniqueIdTable, customPropertyOverrides, 0)
	{
	}

	internal SharedTermMembership(int parentTermSetId, int parentTermId, int termId, string idPath, bool isAvailableForTagging, string customSortOrder, bool isSource, List<int> childTermIdList, ConcurrentDictionary<int, List<Guid>> sortedChildUniqueIdTable, Dictionary<string, string> localCustomPropertyValues, int pinSourceTermSetId)
	{
		termSetId = parentTermSetId;
		this.termId = termId;
		this.idPath = idPath;
		this.isAvailableForTagging = isAvailableForTagging;
		this.customSortOrder = customSortOrder;
		this.isSource = isSource;
		this.parentTermId = parentTermId;
		this.pinSourceTermSetId = pinSourceTermSetId;
		if (childTermIdList != null)
		{
			foreach (int childTermId in childTermIdList)
			{
				ChildTermIds.Add(childTermId);
			}
		}
		if (sortedChildUniqueIdTable != null)
		{
			sortedChildUniqueIds = new ConcurrentDictionary<int, List<Guid>>(sortedChildUniqueIdTable);
		}
		if (localCustomPropertyValues != null)
		{
			localCustomProperties = new Dictionary<string, string>(localCustomPropertyValues, StringComparer.OrdinalIgnoreCase);
		}
	}

	internal virtual void Serialize<T>(XmlWriter writer, SharedItemManager itemManager, SerializationContext<T> context, int clientLcid) where T : SharedItem
	{
		CommonUtilities.ConfirmNotNull(writer, "writer");
		writer.WriteStartElement("TM");
		SharedTermSet termSet = itemManager.GetTermSet(TermSetId);
		writer.WriteAttributeString("a24", termSet.UniqueIdString);
		writer.WriteAttributeString("a12", termSet.GetName(clientLcid, itemManager.TermStore.DefaultLanguage));
		if (ParentTermId != 0)
		{
			SharedTerm sharedTerm = (context.IsForWholeTermSet ? (context[ParentTermId] as SharedTerm) : itemManager.GetTerm(ParentTermId));
			writer.WriteAttributeString("a25", sharedTerm.UniqueIdString);
		}
		GetFullPath(itemManager, context, clientLcid, out var pathInLabels, out var pathInGuids);
		writer.WriteAttributeString("a40", pathInLabels);
		writer.WriteAttributeString("a17", XmlConvert.ToString(IsAvailableForTagging));
		writer.WriteAttributeString("a67", CustomSortOrder);
		writer.WriteAttributeString("a45", pathInGuids);
		if (ChildTermIds.Count > 0)
		{
			writer.WriteAttributeString("a69", XmlConvert.ToString(value: true));
		}
		writer.WriteEndElement();
	}

	internal List<Guid> GetSortedChildUniqueIds(int locale)
	{
		List<Guid> list = null;
		if (SortedChildUniqueIds.ContainsKey(locale))
		{
			list = SortedChildUniqueIds[locale];
		}
		else if (ChildTermIds.Count == 0)
		{
			list = new List<Guid>();
			SortedChildUniqueIds[locale] = list;
		}
		return list;
	}

	private void GetFullPath<T>(SharedItemManager itemManager, SerializationContext<T> context, int lcid, out string pathInLabels, out string pathInGuids) where T : SharedItem
	{
		SharedTerm sharedTerm = (context.IsForWholeTermSet ? (context[TermId] as SharedTerm) : itemManager.GetTerm(TermId));
		SharedTerm sharedTerm2 = sharedTerm;
		int num = ParentTermId;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		List<SharedTerm> list = new List<SharedTerm>();
		while (sharedTerm != null)
		{
			list.Insert(0, sharedTerm);
			sharedTerm = null;
			if (num != 0)
			{
				sharedTerm = (context.IsForWholeTermSet ? (context[num] as SharedTerm) : itemManager.GetTerm(num));
				if (sharedTerm != null)
				{
					num = sharedTerm.Memberships[TermSetId].ParentTermId;
				}
			}
		}
		foreach (SharedTerm item in list)
		{
			if (item != sharedTerm2)
			{
				string value = ((!item.DefaultLabels.ContainsKey(lcid)) ? item.DefaultLabels[itemManager.TermStore.DefaultLanguage] : item.DefaultLabels[lcid]);
				if (stringBuilder.Length != 0)
				{
					stringBuilder.Append(';');
				}
				stringBuilder.Append(value);
			}
			if (stringBuilder2.Length != 0)
			{
				stringBuilder2.Append(';');
			}
			stringBuilder2.Append(item.UniqueIdString);
		}
		pathInLabels = stringBuilder.ToString();
		pathInGuids = stringBuilder2.ToString();
	}
}
