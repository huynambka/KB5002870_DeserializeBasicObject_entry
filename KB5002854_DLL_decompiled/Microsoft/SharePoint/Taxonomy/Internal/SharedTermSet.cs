using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal sealed class SharedTermSet : SharedTermSetItem
{
	private string description;

	private int groupId;

	private bool isAvailableForTagging;

	private bool isOpen;

	private string allNames;

	private string owner;

	private string customSortOrder;

	private IDictionary<int, List<Guid>> sortedChildUniqueIds = new ConcurrentDictionary<int, List<Guid>>();

	private List<int> rootTermIds;

	private string stakeholders;

	private string contact;

	private static readonly char[] Separator = new char[1] { ';' };

	private TermSetType termSetType;

	internal override ItemType ItemType => ItemType.TermSet;

	internal bool IsHashTagsTermSet => base.UniqueId == SharedTermStore.HashTagsTermSetId;

	internal string Description
	{
		get
		{
			return description;
		}
		set
		{
			EnsureItemNotInCache();
			description = value;
		}
	}

	internal int GroupId
	{
		get
		{
			return groupId;
		}
		set
		{
			EnsureItemNotInCache();
			groupId = value;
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

	internal bool IsOpen
	{
		get
		{
			return isOpen;
		}
		set
		{
			EnsureItemNotInCache();
			isOpen = value;
		}
	}

	internal string AllNames
	{
		get
		{
			return allNames;
		}
		set
		{
			EnsureItemNotInCache();
			allNames = value;
		}
	}

	internal IDictionary<int, List<Guid>> SortedChildUniqueIds => sortedChildUniqueIds;

	internal string Owner
	{
		get
		{
			return owner;
		}
		set
		{
			EnsureItemNotInCache();
			owner = value;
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

	internal List<int> RootTermIds
	{
		get
		{
			if (rootTermIds == null)
			{
				rootTermIds = new List<int>();
			}
			return rootTermIds;
		}
	}

	internal string Stakeholders
	{
		get
		{
			return stakeholders;
		}
		set
		{
			EnsureItemNotInCache();
			stakeholders = value;
		}
	}

	internal string Contact
	{
		get
		{
			return contact;
		}
		set
		{
			EnsureItemNotInCache();
			contact = value;
		}
	}

	internal TermSetType Type
	{
		get
		{
			return termSetType;
		}
		set
		{
			EnsureItemNotInCache();
			termSetType = value;
		}
	}

	private SharedTermSet()
	{
	}

	internal SharedTermSet(IDataReader dataReader)
		: base(dataReader)
	{
		if (!dataReader.IsNull("a11"))
		{
			Description = dataReader.GetString("a11");
		}
		GroupId = dataReader.GetInt("a1");
		isAvailableForTagging = dataReader.GetBoolean("a17");
		IsOpen = dataReader.GetBoolean("a16");
		AllNames = dataReader.GetString("a12");
		Owner = dataReader.GetString("a14");
		if (!dataReader.IsNull("a67"))
		{
			CustomSortOrder = dataReader.GetString("a67");
		}
		if (!dataReader.IsNull("a18"))
		{
			Stakeholders = dataReader.GetString("a18");
		}
		if (!dataReader.IsNull("a68"))
		{
			Contact = dataReader.GetString("a68");
		}
		Type = (TermSetType)dataReader.GetInt("a15");
	}

	internal SharedTermSet(string allNames, Guid newTermSetUniqueId, int groupId, int temporaryId, Guid siteGroupId)
		: base(newTermSetUniqueId, temporaryId, siteGroupId)
	{
		AllNames = allNames;
		GroupId = groupId;
		Description = string.Empty;
		isAvailableForTagging = true;
		IsOpen = false;
		Owner = string.Empty;
		CustomSortOrder = null;
		Stakeholders = string.Empty;
		Contact = string.Empty;
		Type = TermSetType.Regular;
	}

	internal SharedTermSet(SharedTermSet source)
		: base(source)
	{
		Description = source.Description;
		GroupId = source.GroupId;
		isAvailableForTagging = source.IsAvailableForTagging;
		IsOpen = source.IsOpen;
		AllNames = source.AllNames;
		Owner = source.Owner;
		CustomSortOrder = source.CustomSortOrder;
		Stakeholders = source.Stakeholders;
		Contact = source.Contact;
		Type = source.Type;
		rootTermIds = CommonUtilities.Clone(source.rootTermIds);
		if (source.sortedChildUniqueIds != null)
		{
			sortedChildUniqueIds = new ConcurrentDictionary<int, List<Guid>>(source.sortedChildUniqueIds);
		}
		customProperties = new Dictionary<string, string>(source.CustomProperties, source.CustomProperties.Comparer);
	}

	internal void AddRootTermId(int termId)
	{
		AddRootTermId(termId, checkForContains: true);
	}

	private void AddRootTermId(int termId, bool checkForContains)
	{
		EnsureItemNotInCache();
		if (!checkForContains || !RootTermIds.Contains(termId))
		{
			RootTermIds.Add(termId);
		}
	}

	internal void AddStakeholder(string stakeholderName)
	{
		EnsureItemNotInCache();
		if (!string.IsNullOrEmpty(Stakeholders))
		{
			Stakeholders += Separator[0];
		}
		Stakeholders += stakeholderName;
	}

	internal bool DeleteStakeholder(string stakeholderName)
	{
		EnsureItemNotInCache();
		bool result = false;
		List<string> stakeholderCollection = GetStakeholderCollection();
		stakeholders = string.Empty;
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string item in stakeholderCollection)
		{
			if (string.Compare(item, stakeholderName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				result = true;
				continue;
			}
			if (!flag)
			{
				stringBuilder.Append(Separator);
			}
			else
			{
				flag = false;
			}
			stringBuilder.Append(item);
		}
		stakeholders = stringBuilder.ToString();
		return result;
	}

	internal void DeserializeRootTerms(IDataReader reader)
	{
		CommonUtilities.ConfirmNotNull(reader, "reader");
		int termId = reader.GetInt("a34");
		AddRootTermId(termId, checkForContains: false);
	}

	internal override SharedItem GetClone()
	{
		return new SharedTermSet(this);
	}

	internal List<Guid> GetSortedChildUniqueIds(int locale)
	{
		List<Guid> list = null;
		if (SortedChildUniqueIds.ContainsKey(locale))
		{
			list = SortedChildUniqueIds[locale];
		}
		else if (RootTermIds.Count == 0)
		{
			list = new List<Guid>();
			SortedChildUniqueIds[locale] = list;
		}
		return list;
	}

	internal List<string> GetStakeholderCollection()
	{
		string text = Stakeholders;
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(Separator, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string item in array2)
			{
				list.Add(item);
			}
		}
		return list;
	}

	internal override void SerializeToExternalFormat<T>(XmlWriter writer, SharedItemManager itemManager, SerializationContext<T> context, int lcid, int termSetId, string wssIds)
	{
		CommonUtilities.ConfirmNotNull(writer, "writer");
		writer.WriteStartElement("TS");
		writer.WriteAttributeString("a9", XmlConvert.ToString(base.UniqueId));
		writer.WriteAttributeString("a17", XmlConvert.ToString(isAvailableForTagging));
		writer.WriteAttributeString("a11", Description);
		writer.WriteAttributeString("a16", XmlConvert.ToString(IsOpen));
		writer.WriteAttributeString("a12", GetName(lcid, itemManager.TermStore.DefaultLanguage));
		writer.WriteAttributeString("a68", Contact);
		writer.WriteEndElement();
	}

	internal void RemoveRootTermId(int termId)
	{
		EnsureItemNotInCache();
		RootTermIds.Remove(termId);
	}

	internal static string GetName(string allNames, int currentLcid, int defaultLcid)
	{
		Dictionary<int, string> names = ParseTermSetName(allNames);
		return GetName(names, currentLcid, defaultLcid);
	}

	internal string GetName(int currentLcid, int defaultLcid)
	{
		return GetName(AllNames, currentLcid, defaultLcid);
	}

	internal void SetName(Dictionary<int, string> updatedNames)
	{
		AllNames = GetAllNames(updatedNames);
	}

	internal static string GetAllNames(Dictionary<int, string> updatedNames)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<int, string> updatedName in updatedNames)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append(';');
			}
			stringBuilder.Append(updatedName.Key.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append('|');
			stringBuilder.Append(updatedName.Value);
		}
		return stringBuilder.ToString();
	}

	internal static string GetName(Dictionary<int, string> names, int currentLcid, int defaultLcid)
	{
		string text = null;
		if (names.ContainsKey(currentLcid))
		{
			return names[currentLcid];
		}
		return names[defaultLcid];
	}

	internal Dictionary<int, string> ParseTermSetName()
	{
		return ParseTermSetName(AllNames);
	}

	internal static Dictionary<int, string> ParseTermSetName(string allNames)
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		string[] array = allNames.Split(';');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split('|');
			bool flag = false;
			if (array3.Length == 2 && int.TryParse(array3[0], out var result))
			{
				dictionary[result] = array3[1];
				flag = true;
			}
			if (!flag)
			{
				ULS.SendTraceTag(1701262443u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "The internal names of the term set are invalid: {0}", allNames);
				throw new ArgumentException(Resources.GetString("ErrorInvalidAllNames"), allNames);
			}
		}
		return dictionary;
	}

	internal static bool IsCurrentNameChanged(SharedTermSet sharedTermSet1, SharedTermSet sharedTermSet2, int currentLcid)
	{
		bool result = true;
		Dictionary<int, string> dictionary = ParseTermSetName(sharedTermSet1.AllNames);
		Dictionary<int, string> dictionary2 = ParseTermSetName(sharedTermSet2.AllNames);
		bool flag = dictionary.ContainsKey(currentLcid);
		bool flag2 = dictionary2.ContainsKey(currentLcid);
		if (flag == flag2 && flag && flag2 && dictionary[currentLcid].Equals(dictionary2[currentLcid], StringComparison.Ordinal))
		{
			result = false;
		}
		return result;
	}
}
