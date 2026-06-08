using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Taxonomy.WebServices;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal sealed class SharedTerm : SharedTermSetItem
{
	internal const int NoParentId = 0;

	internal const int NoPinning = 0;

	private const string ElementNameLabels = "LS";

	private const string ElementNameDescriptions = "DS";

	private const string ElementNameMemberships = "TMS";

	private const string ElementNameMergedIds = "MIS";

	private Dictionary<int, string> defaultLabels;

	private Dictionary<int, string> descriptions;

	private bool isDeleted;

	private bool isDeprecated;

	private int clientId;

	private DateTime lastUsedTime;

	private List<Guid> mergedUniqueIds;

	private Dictionary<int, List<string>> nonDefaultLabels;

	private string owner;

	private Dictionary<int, SharedTermMembership> memberships;

	private int useCount;

	internal override bool InCache
	{
		get
		{
			return base.InCache;
		}
		set
		{
			base.InCache = value;
			foreach (SharedTermMembership value2 in memberships.Values)
			{
				value2.InCache = value;
			}
		}
	}

	internal override ItemType ItemType => ItemType.Term;

	internal Dictionary<int, string> DefaultLabels
	{
		get
		{
			if (defaultLabels == null)
			{
				defaultLabels = new Dictionary<int, string>();
			}
			return defaultLabels;
		}
	}

	internal Dictionary<int, string> Descriptions
	{
		get
		{
			if (descriptions == null)
			{
				descriptions = new Dictionary<int, string>();
			}
			return descriptions;
		}
	}

	internal bool IsDeleted
	{
		get
		{
			return isDeleted;
		}
		set
		{
			EnsureItemNotInCache();
			isDeleted = value;
		}
	}

	internal bool IsDeprecated
	{
		get
		{
			return isDeprecated;
		}
		set
		{
			EnsureItemNotInCache();
			isDeprecated = value;
		}
	}

	internal int ClientId
	{
		get
		{
			return clientId;
		}
		set
		{
			EnsureItemNotInCache();
			clientId = value;
		}
	}

	internal DateTime LastUsedTime
	{
		get
		{
			return lastUsedTime;
		}
		set
		{
			EnsureItemNotInCache();
			lastUsedTime = value;
		}
	}

	internal Dictionary<int, SharedTermMembership> Memberships
	{
		get
		{
			if (memberships == null)
			{
				memberships = new Dictionary<int, SharedTermMembership>();
			}
			return memberships;
		}
	}

	internal override List<Guid> MergedUniqueIds
	{
		get
		{
			if (mergedUniqueIds == null)
			{
				mergedUniqueIds = new List<Guid>();
			}
			return mergedUniqueIds;
		}
	}

	internal Dictionary<int, List<string>> NonDefaultLabels
	{
		get
		{
			if (nonDefaultLabels == null)
			{
				nonDefaultLabels = new Dictionary<int, List<string>>();
			}
			return nonDefaultLabels;
		}
	}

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

	internal int UseCount
	{
		get
		{
			return useCount;
		}
		set
		{
			EnsureItemNotInCache();
			useCount = value;
		}
	}

	private SharedTerm()
	{
	}

	internal SharedTerm(IDataReader reader)
		: base(reader)
	{
		CommonUtilities.ConfirmNotNull(reader, "reader");
		IsDeleted = reader.GetBoolean("a22");
		isDeprecated = reader.GetBoolean("a21");
		if (!reader.IsNull("a19"))
		{
			LastUsedTime = reader.GetDateTime("a19");
		}
		Owner = reader.GetString("a14");
		UseCount = reader.GetInt("a20");
		if (!reader.IsNull("a23"))
		{
			string text = reader.GetString("a23");
			char[] separator = new char[1] { '\\' };
			string[] array = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string g in array2)
			{
				MergedUniqueIds.Add(new Guid(g));
			}
		}
	}

	internal SharedTerm(string name, int lcid, Guid newTermId, SharedTermSet parentSharedTermSet, SharedTerm parentSharedTerm, int temporaryId, Guid siteGroupId)
		: base(newTermId, temporaryId, siteGroupId)
	{
		defaultLabels = new Dictionary<int, string>();
		defaultLabels.Add(lcid, name);
		IsDeleted = false;
		isDeprecated = false;
		clientId = -1;
		LastUsedTime = DateTime.UtcNow;
		Owner = string.Empty;
		UseCount = 0;
		descriptions = new Dictionary<int, string>();
		nonDefaultLabels = new Dictionary<int, List<string>>();
		int parentTermId = 0;
		if (parentSharedTerm != null)
		{
			parentTermId = parentSharedTerm.Id;
		}
		SharedTermMembership value = new SharedTermMembership(parentSharedTermSet.Id, parentTermId, temporaryId, string.Empty, isAvailableForTagging: true, null, isSource: true, null, null, null);
		memberships = new Dictionary<int, SharedTermMembership>();
		memberships.Add(parentSharedTermSet.Id, value);
	}

	internal SharedTerm(SharedTerm source)
		: base(source)
	{
		IsDeleted = source.IsDeleted;
		isDeprecated = source.IsDeprecated;
		clientId = source.ClientId;
		LastUsedTime = source.LastUsedTime;
		Owner = source.Owner;
		UseCount = source.UseCount;
		descriptions = new Dictionary<int, string>(source.Descriptions);
		customProperties = new Dictionary<string, string>(source.CustomProperties, source.CustomProperties.Comparer);
		defaultLabels = new Dictionary<int, string>(source.DefaultLabels);
		nonDefaultLabels = new Dictionary<int, List<string>>();
		foreach (int key in source.NonDefaultLabels.Keys)
		{
			nonDefaultLabels.Add(key, new List<string>(source.nonDefaultLabels[key]));
		}
		memberships = new Dictionary<int, SharedTermMembership>();
		foreach (int key2 in source.Memberships.Keys)
		{
			SharedTermMembership sharedTermMembership = source.Memberships[key2];
			memberships.Add(key2, new SharedTermMembership(sharedTermMembership.TermSetId, sharedTermMembership.ParentTermId, sharedTermMembership.TermId, string.Empty, sharedTermMembership.IsAvailableForTagging, sharedTermMembership.CustomSortOrder, sharedTermMembership.IsSource, sharedTermMembership.ChildTermIds, sharedTermMembership.SortedChildUniqueIds, sharedTermMembership.LocalCustomProperties, sharedTermMembership.PinSourceTermSetId));
		}
		mergedUniqueIds = new List<Guid>(source.MergedUniqueIds);
	}

	internal List<int> GetMatchingTermSetIdsByProperty(string propertyName, string propertyValue, StringMatchOption stringMatchOption)
	{
		List<int> list = new List<int>();
		foreach (int key in Memberships.Keys)
		{
			SharedTermMembership sharedTermMembership = Memberships[key];
			bool flag = false;
			if (sharedTermMembership.LocalCustomProperties.ContainsKey(propertyName))
			{
				if (ContainsProperty(sharedTermMembership.LocalCustomProperties, propertyName, propertyValue, stringMatchOption))
				{
					flag = true;
				}
			}
			else if (ContainsProperty(base.CustomProperties, propertyName, propertyValue, stringMatchOption))
			{
				flag = true;
			}
			if (flag)
			{
				list.Add(key);
			}
		}
		return list;
	}

	internal void CreateLabel(string labelName, int lcid, bool isDefault)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(labelName, "labelName");
		if (!NonDefaultLabels.ContainsKey(lcid))
		{
			NonDefaultLabels.Add(lcid, new List<string>());
		}
		foreach (string item in NonDefaultLabels[lcid])
		{
			if (labelName.Equals(item, StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(Resources.GetFormattedString("ErrorDuplicatedLabels", labelName));
			}
		}
		if (isDefault)
		{
			if (DefaultLabels.ContainsKey(lcid))
			{
				string labelName2 = DefaultLabels[lcid];
				DefaultLabels.Remove(lcid);
				CreateLabel(labelName2, lcid, isDefault: false);
			}
			DefaultLabels[lcid] = labelName;
		}
		else
		{
			if (DefaultLabels.ContainsKey(lcid) && labelName.Equals(DefaultLabels[lcid], StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(Resources.GetFormattedString("ErrorDuplicatedLabels", labelName));
			}
			nonDefaultLabels[lcid].Add(labelName);
		}
	}

	internal void DeleteLabel(string labelName, int lcid, bool isDefault)
	{
		bool flag = false;
		if (isDefault)
		{
			if (DefaultLabels.ContainsKey(lcid) && DefaultLabels[lcid].Equals(labelName, StringComparison.OrdinalIgnoreCase))
			{
				DefaultLabels.Remove(lcid);
				flag = true;
			}
		}
		else if (NonDefaultLabels.ContainsKey(lcid))
		{
			flag = NonDefaultLabels[lcid].Remove(labelName);
		}
		if (!flag)
		{
			throw new ArgumentException(Resources.GetFormattedString("ErrorLabelDoesNotExist", labelName, lcid), "labelName");
		}
	}

	internal void DeserializeDescription(IDataReader reader)
	{
		CommonUtilities.ConfirmNotNull(reader, "reader");
		int key = reader.GetInt("a33");
		if (!reader.IsNull("a11"))
		{
			string value = reader.GetString("a11");
			Descriptions.Add(key, value);
		}
	}

	internal void DeserializeLabel(IDataReader reader)
	{
		CommonUtilities.ConfirmNotNull(reader, "reader");
		int key = reader.GetInt("a33");
		string text = reader.GetString("a32");
		bool flag = false;
		if (!reader.IsNull("a31"))
		{
			flag = reader.GetBoolean("a31");
		}
		if (flag)
		{
			DefaultLabels.Add(key, text);
			return;
		}
		List<string> list = null;
		if (!NonDefaultLabels.ContainsKey(key) || NonDefaultLabels[key] == null)
		{
			list = new List<string>();
			NonDefaultLabels[key] = list;
		}
		else
		{
			list = NonDefaultLabels[key];
		}
		list.Add(text);
	}

	internal void DeserializeMembership(IDataReader reader)
	{
		CommonUtilities.ConfirmNotNull(reader, "reader");
		SharedTermMembership sharedTermMembership = null;
		sharedTermMembership = ((!reader.Contains("a41")) ? new SharedTermMembership(reader) : new SharedTermMembershipWithFullPath(reader));
		sharedTermMembership.InCache = InCache;
		Memberships[sharedTermMembership.TermSetId] = sharedTermMembership;
	}

	internal override void DeserializeCustomProperties(IDataReader reader)
	{
		CommonUtilities.ConfirmNotNull(reader, "reader");
		int num = reader.GetInt("a34");
		int num2 = reader.GetInt("a24");
		string text = reader.GetString("a37");
		string value = reader.GetString("a38");
		if (num2 == 0)
		{
			base.CustomProperties[text] = value;
			return;
		}
		SharedTermMembership value2 = null;
		if (!Memberships.TryGetValue(num2, out value2) || value2 == null)
		{
			ULS.SendTraceTag(284102u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid override custom property {0} in term {1} for term set {2} because the term does not exist in the term set.", text, num, num2);
		}
		else
		{
			value2.LocalCustomProperties[text] = value;
		}
	}

	internal void DeserializeChildTerm(IDataReader reader)
	{
		int num = reader.GetInt("a24");
		int num2 = reader.GetInt("a57");
		if (Memberships.ContainsKey(num) && Memberships[num] != null)
		{
			SharedTermMembership sharedTermMembership = Memberships[num];
			if (!sharedTermMembership.ChildTermIds.Contains(num2))
			{
				sharedTermMembership.ChildTermIds.Add(num2);
			}
			return;
		}
		ULS.SendTraceTag(1701995617u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Missing term set {0} for taxonomy term {1} when retriving child term {2}", num, base.Id, num2);
		throw new XmlException();
	}

	internal override SharedItem GetClone()
	{
		return new SharedTerm(this);
	}

	internal string GetName(int termStoreDefaultLcid, int lcid)
	{
		int key = lcid;
		if (!DefaultLabels.ContainsKey(lcid))
		{
			key = termStoreDefaultLcid;
		}
		return DefaultLabels[key];
	}

	internal SharedTermMembership GetSourceMembership()
	{
		SharedTermMembership result = null;
		foreach (SharedTermMembership value in Memberships.Values)
		{
			if (value.IsSource)
			{
				result = value;
				break;
			}
		}
		return result;
	}

	internal static void SerializeToExternalFormat(XmlWriter writer, SuggestionReturnObject suggestion)
	{
		CommonUtilities.ConfirmNotNull(writer, "writer");
		writer.WriteStartElement("T");
		writer.WriteAttributeString("a9", suggestion.UniqueId.ToString());
		writer.WriteAttributeString("a21", XmlConvert.ToString(value: false));
		writer.WriteAttributeString("a61", XmlConvert.ToString(0));
		writer.WriteStartElement("LS");
		writer.WriteStartElement("TL");
		writer.WriteAttributeString("a32", suggestion.DefaultLabel);
		writer.WriteAttributeString("a31", XmlConvert.ToString(value: true));
		writer.WriteEndElement();
		if (!string.IsNullOrEmpty(suggestion.Synonyms))
		{
			string[] array = suggestion.Synonyms.Split(';');
			string[] array2 = array;
			foreach (string text in array2)
			{
				string value = text.Trim();
				writer.WriteStartElement("TL");
				writer.WriteAttributeString("a32", value);
				writer.WriteAttributeString("a31", XmlConvert.ToString(value: false));
				writer.WriteEndElement();
			}
		}
		writer.WriteEndElement();
		writer.WriteStartElement("DS");
		writer.WriteStartElement("TD");
		writer.WriteAttributeString("a11", suggestion.Description);
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement("TMS");
		checked
		{
			foreach (string path in suggestion.Paths)
			{
				int num = path.IndexOf(':');
				string value2;
				string value3;
				if (num == -1)
				{
					value2 = path.Substring(1, path.Length - 2);
					value3 = "";
				}
				else
				{
					value2 = path.Substring(1, num - 1);
					value3 = path.Substring(num + 1, path.Length - num - 2);
				}
				writer.WriteStartElement("TM");
				if (suggestion.IsKeyword)
				{
					writer.WriteAttributeString("a24", Guid.Empty.ToString());
				}
				else
				{
					writer.WriteAttributeString("a24", suggestion.TermSetId.ToString());
				}
				writer.WriteAttributeString("a12", value2);
				writer.WriteAttributeString("a40", value3);
				writer.WriteAttributeString("a17", XmlConvert.ToString(value: true));
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			writer.WriteEndElement();
		}
	}

	internal override void SerializeToExternalFormat<T>(XmlWriter writer, SharedItemManager itemManager, SerializationContext<T> context, int clientLcid, int termSetId, string wssIds)
	{
		CommonUtilities.ConfirmNotNull(writer, "writer");
		writer.WriteStartElement("T");
		writer.WriteAttributeString("a9", base.UniqueIdString);
		writer.WriteAttributeString("a21", XmlConvert.ToString(IsDeprecated));
		writer.WriteAttributeString("a61", XmlConvert.ToString(clientId));
		if (context != null && context.ItemIdToOrder != null && context.ItemIdToOrder.ContainsKey(base.Id))
		{
			writer.WriteAttributeString("a72", XmlConvert.ToString(context.ItemIdToOrder[base.Id]));
		}
		if (!string.IsNullOrEmpty(wssIds))
		{
			writer.WriteAttributeString("a1000", wssIds);
		}
		writer.WriteStartElement("LS");
		writer.WriteStartElement("TL");
		if (DefaultLabels.ContainsKey(clientLcid))
		{
			writer.WriteAttributeString("a32", DefaultLabels[clientLcid]);
		}
		else if (DefaultLabels.ContainsKey(itemManager.TermStore.DefaultLanguage))
		{
			writer.WriteAttributeString("a32", DefaultLabels[itemManager.TermStore.DefaultLanguage]);
		}
		else
		{
			ULS.SendTraceTag(1667457845u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "SharedTerm with ID '{0}' missing default label for client LCID '{1}' and default language '{2}'.", base.UniqueIdString, clientLcid.ToString(CultureInfo.InvariantCulture), itemManager.TermStore.DefaultLanguage.ToString(CultureInfo.InvariantCulture));
		}
		writer.WriteAttributeString("a31", XmlConvert.ToString(value: true));
		writer.WriteEndElement();
		List<string> list = null;
		if (NonDefaultLabels.ContainsKey(clientLcid))
		{
			list = NonDefaultLabels[clientLcid];
		}
		else if (NonDefaultLabels.ContainsKey(itemManager.TermStore.DefaultLanguage))
		{
			list = NonDefaultLabels[itemManager.TermStore.DefaultLanguage];
		}
		if (list != null)
		{
			foreach (string item in list)
			{
				writer.WriteStartElement("TL");
				writer.WriteAttributeString("a32", item);
				writer.WriteAttributeString("a31", XmlConvert.ToString(value: false));
				writer.WriteEndElement();
			}
		}
		writer.WriteEndElement();
		writer.WriteStartElement("DS");
		if (Descriptions.ContainsKey(clientLcid))
		{
			writer.WriteStartElement("TD");
			writer.WriteAttributeString("a11", Descriptions[clientLcid]);
			writer.WriteEndElement();
		}
		else if (Descriptions.ContainsKey(itemManager.TermStore.DefaultLanguage))
		{
			writer.WriteStartElement("TD");
			writer.WriteAttributeString("a11", Descriptions[itemManager.TermStore.DefaultLanguage]);
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
		writer.WriteStartElement("TMS");
		if (termSetId != 0)
		{
			if (Memberships.ContainsKey(termSetId) && Memberships[termSetId] != null)
			{
				Memberships[termSetId].Serialize(writer, itemManager, context, clientLcid);
			}
		}
		else
		{
			foreach (KeyValuePair<int, SharedTermMembership> membership in Memberships)
			{
				membership.Value.Serialize(writer, itemManager, context, clientLcid);
			}
		}
		writer.WriteEndElement();
		if (MergedUniqueIds.Count > 0)
		{
			writer.WriteStartElement("MIS");
			foreach (Guid mergedUniqueId in MergedUniqueIds)
			{
				writer.WriteStartElement("MI");
				writer.WriteAttributeString("a9", XmlConvert.ToString(mergedUniqueId));
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
	}

	internal void SetAsSourceTerm(int termSetId)
	{
		EnsureItemNotInCache();
		SharedTermMembership sourceMembership = GetSourceMembership();
		sourceMembership.IsSource = false;
		Memberships[termSetId].IsSource = true;
	}

	internal void SetDefaultLabelForLanguage(int labelLcid, string labelValue, bool labelIsDefault)
	{
		if (!labelIsDefault)
		{
			EnsureItemNotInCache();
			List<string> list = NonDefaultLabels[labelLcid];
			list.Remove(labelValue);
			string item = DefaultLabels[labelLcid];
			if (!list.Contains(item))
			{
				list.Add(item);
			}
			DefaultLabels[labelLcid] = labelValue;
		}
	}

	internal void SetLabelLanguage(int lcid, string value, int newLcid)
	{
		if (lcid == newLcid)
		{
			return;
		}
		EnsureItemNotInCache();
		List<string> list = NonDefaultLabels[lcid];
		list.Remove(value);
		if (DefaultLabels.ContainsKey(newLcid))
		{
			if (!NonDefaultLabels.ContainsKey(newLcid))
			{
				NonDefaultLabels[newLcid] = new List<string>();
			}
			NonDefaultLabels[newLcid].Add(value);
		}
		else
		{
			DefaultLabels[newLcid] = value;
		}
	}

	internal void EditLabel(int lcid, bool isDefault, string oldLabel, string newLabel)
	{
		EnsureItemNotInCache();
		if (isDefault)
		{
			DefaultLabels[lcid] = newLabel;
			ULS.SendTraceTag(830041910u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "The default label of Term '{0}' in LCID {1} has been modified", base.UniqueIdString, lcid);
		}
		else if (NonDefaultLabels.ContainsKey(lcid) && NonDefaultLabels[lcid] != null)
		{
			List<string> list = NonDefaultLabels[lcid];
			if (list.Contains(oldLabel))
			{
				list.Remove(oldLabel);
				list.Add(newLabel);
				ULS.SendTraceTag(830041911u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "A non-default label of Term '{0}' in LCID {1} has been modified", base.UniqueId.ToString(), lcid);
			}
			else
			{
				ULS.SendTraceTag(830041912u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "The Label is out of sync with the related Term object.");
			}
		}
		else
		{
			ULS.SendTraceTag(830041913u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "The Label is using a lcid that is not initialized in the related Term object");
		}
	}

	internal void MergeLabels(SharedTerm termToMerge)
	{
		EnsureItemNotInCache();
		foreach (int key in DefaultLabels.Keys)
		{
			bool flag = false;
			if (!termToMerge.DefaultLabels.ContainsKey(key))
			{
				termToMerge.DefaultLabels[key] = DefaultLabels[key];
			}
			else if (!DefaultLabels[key].Equals(termToMerge.DefaultLabels[key], StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			List<string> list = null;
			list = ((!NonDefaultLabels.ContainsKey(key)) ? new List<string>() : new List<string>(NonDefaultLabels[key]));
			if (flag)
			{
				list.Add(DefaultLabels[key]);
			}
			if (!termToMerge.NonDefaultLabels.ContainsKey(key))
			{
				termToMerge.NonDefaultLabels[key] = list;
			}
			else
			{
				List<string> list2 = termToMerge.NonDefaultLabels[key];
				foreach (string item in list)
				{
					if (!CommonUtilities.ContainsString(list2, item, StringComparison.OrdinalIgnoreCase))
					{
						list2.Add(item);
					}
				}
			}
			string text = null;
			foreach (string item2 in termToMerge.NonDefaultLabels[key])
			{
				if (termToMerge.DefaultLabels[key].Equals(item2, StringComparison.OrdinalIgnoreCase))
				{
					text = item2;
					break;
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				termToMerge.NonDefaultLabels[key].Remove(text);
			}
		}
	}

	internal void MergeDescriptions(SharedTerm termToMerge)
	{
		EnsureItemNotInCache();
		foreach (KeyValuePair<int, string> description in Descriptions)
		{
			if (!termToMerge.Descriptions.ContainsKey(description.Key) || string.IsNullOrEmpty(termToMerge.Descriptions[description.Key]))
			{
				termToMerge.Descriptions[description.Key] = description.Value;
			}
		}
	}

	internal void MergeCustomProperties(SharedTerm termToMerge)
	{
		EnsureItemNotInCache();
		MergeCustomProperties(base.CustomProperties, termToMerge.CustomProperties);
		foreach (int key in termToMerge.Memberships.Keys)
		{
			SharedTermMembership sharedTermMembership = termToMerge.Memberships[key];
			SharedTermMembership value = null;
			if (Memberships.TryGetValue(key, out value))
			{
				MergeCustomProperties(value.LocalCustomProperties, sharedTermMembership.LocalCustomProperties);
			}
		}
	}

	internal static void MergeCustomProperties(Dictionary<string, string> sourceCustomProperties, Dictionary<string, string> targetCustomProperties)
	{
		foreach (KeyValuePair<string, string> sourceCustomProperty in sourceCustomProperties)
		{
			if (!targetCustomProperties.ContainsKey(sourceCustomProperty.Key))
			{
				targetCustomProperties[sourceCustomProperty.Key] = sourceCustomProperty.Value;
			}
		}
	}

	internal void MergeMemberships(SharedTerm termToMerge, int orphanedTermsTermSetId, out Dictionary<int, List<int>> childTermsToModify, out Dictionary<int, int> parentTermsToModify, out List<int> parentTermSetsToModify)
	{
		EnsureItemNotInCache();
		childTermsToModify = new Dictionary<int, List<int>>();
		parentTermsToModify = new Dictionary<int, int>();
		parentTermSetsToModify = new List<int>();
		foreach (KeyValuePair<int, SharedTermMembership> membership in Memberships)
		{
			SharedTermMembership value = membership.Value;
			if (termToMerge.Memberships.ContainsKey(membership.Key))
			{
				SharedTermMembership sharedTermMembership = termToMerge.Memberships[membership.Key];
				sharedTermMembership.ChildTermIds.AddRange(value.ChildTermIds);
				childTermsToModify.Add(value.TermSetId, new List<int>(value.ChildTermIds));
			}
			else if (value.TermSetId != orphanedTermsTermSetId)
			{
				termToMerge.Memberships[membership.Key] = new SharedTermMembership(value.TermSetId, value.ParentTermId, value.TermId, null, value.IsAvailableForTagging, value.CustomSortOrder, isSource: false, new List<int>(value.ChildTermIds), null, value.LocalCustomProperties);
				childTermsToModify.Add(value.TermSetId, new List<int>(value.ChildTermIds));
			}
			if (value.ParentTermId != 0)
			{
				parentTermsToModify.Add(value.TermSetId, value.ParentTermId);
			}
			else
			{
				parentTermSetsToModify.Add(value.TermSetId);
			}
		}
	}

	private static bool ContainsProperty(Dictionary<string, string> properties, string propertyName, string propertyValue, StringMatchOption stringMatchOption)
	{
		bool flag = false;
		string value = null;
		if (properties.TryGetValue(propertyName, out value))
		{
			flag = propertyValue == null;
			if (!flag)
			{
				flag = ((stringMatchOption == StringMatchOption.ExactMatch) ? propertyValue.Equals(value, StringComparison.OrdinalIgnoreCase) : propertyValue.StartsWith(value, StringComparison.OrdinalIgnoreCase));
			}
		}
		return flag;
	}
}
