using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal static class SandboxXmlGenerator
{
	internal const string RootElementName = "Root";

	internal const int EmptyPermissionGroupId = 0;

	private const string rootStart = "<r>";

	private const string rootEnd = "</r>";

	internal static void GetXml(SandboxItem item, TermStore termStore, XmlWriter writer)
	{
		SharedItem sharedItem = item.SharedItem;
		if (sharedItem is SharedTerm)
		{
			GetTermXml(item, termStore.PartitionId, termStore.KeywordsTermSet.InternalId, writer);
		}
		else if (sharedItem is SharedTermSet)
		{
			GetTermSetXml(item, termStore.PartitionId, writer);
		}
		else if (sharedItem is SharedGroup)
		{
			GetGroupXml(item, termStore.PartitionId, writer);
		}
		item.IsXmlGenerated = true;
	}

	internal static void GetTermStoreXml(TermStoreSandboxItem item, TermStore termStore, XmlWriter writer)
	{
		if ((item.OperationType & SandboxOperationType.Edit) == SandboxOperationType.Edit)
		{
			GetTermStoreEditXml(item, termStore.PartitionId, writer);
		}
	}

	private static void FindNonMatchingPairs<T>(Dictionary<T, string> firstDictionary, Dictionary<T, string> secondDictionary, out Dictionary<T, string> unmatchedValuesFromFirstDictionary)
	{
		unmatchedValuesFromFirstDictionary = new Dictionary<T, string>();
		foreach (KeyValuePair<T, string> item in firstDictionary)
		{
			if (!secondDictionary.ContainsKey(item.Key) || string.Compare(secondDictionary[item.Key], item.Value, StringComparison.Ordinal) != 0)
			{
				unmatchedValuesFromFirstDictionary.Add(item.Key, item.Value);
			}
		}
	}

	private static void GetGroupAddOrEditXml(SandboxItem item, Guid partitionId, XmlWriter writer)
	{
		SharedGroup sharedGroup = item.SharedItem as SharedGroup;
		writer.WriteStartElement("G");
		GetSharedItemXml(item, partitionId, writer);
		writer.WriteAttributeString("a11", sharedGroup.Description);
		writer.WriteAttributeString("a12", sharedGroup.Name);
		writer.WriteAttributeString("a15", XmlConvert.ToString((int)sharedGroup.Type));
		GetGroupPermissionsXml(item, partitionId, writer);
		writer.WriteEndElement();
		writer.Flush();
	}

	private static void GetGroupDeleteXml(SandboxItem item, Guid partitiondId, XmlWriter writer)
	{
		writer.WriteStartElement("G");
		GetSharedItemDeleteXml(item, partitiondId, writer);
		writer.WriteEndElement();
		writer.Flush();
	}

	private static void GetGroupXml(SandboxItem item, Guid partitiondId, XmlWriter writer)
	{
		if ((item.OperationType & SandboxOperationType.Delete) == SandboxOperationType.Delete)
		{
			GetGroupDeleteXml(item, partitiondId, writer);
		}
		else if ((item.OperationType & SandboxOperationType.Edit) == SandboxOperationType.Edit || (item.OperationType & SandboxOperationType.Add) == SandboxOperationType.Add)
		{
			GetGroupAddOrEditXml(item, partitiondId, writer);
		}
	}

	private static void GetGroupPermissionsXml(SandboxItem item, Guid partitionId, XmlWriter writer)
	{
		SharedGroup sharedGroup = item.SharedItem as SharedGroup;
		SharedGroup sharedGroup2 = item.OriginalSharedItem as SharedGroup;
		SPAcl<TaxonomyRights> acl = sharedGroup.Acl;
		List<Guid> siteCollectionIds = sharedGroup.SiteCollectionIds;
		SPAcl<TaxonomyRights> originalAcl = null;
		List<Guid> originalSiteCollectionIds = null;
		SharedUrlStringCollection originalSiteCollectionUrls = null;
		if (sharedGroup2 != null)
		{
			originalAcl = sharedGroup2.Acl;
			originalSiteCollectionIds = sharedGroup2.SiteCollectionIds;
			originalSiteCollectionUrls = sharedGroup2.SiteCollectionUrls;
		}
		GetPermissionsXml(originalAcl, acl, siteCollectionIds, originalSiteCollectionIds, partitionId, sharedGroup.Id, writer);
		GetPermissionXmlForSiteCollectionUrls(originalSiteCollectionUrls, sharedGroup.SiteCollectionUrls, partitionId, sharedGroup.Id, writer);
	}

	private static void GetPermissionsXml(SPAcl<TaxonomyRights> originalAcl, SPAcl<TaxonomyRights> currentAcl, List<Guid> sharedSiteCollectionIds, List<Guid> originalSiteCollectionIds, Guid partitionId, int groupId, XmlWriter writer)
	{
		if (originalAcl != null)
		{
			foreach (SPAce<TaxonomyRights> item in currentAcl)
			{
				SPAce<TaxonomyRights> val = originalAcl[item.PrincipalName];
				if (val == null)
				{
					GetPermissionAddOrEditXml(CommandAction.Add, partitionId, groupId, item, writer);
				}
				else if (item.GrantRightsMask != val.GrantRightsMask)
				{
					GetPermissionAddOrEditXml(CommandAction.Edit, partitionId, groupId, item, writer);
				}
			}
			foreach (SPAce<TaxonomyRights> item2 in originalAcl)
			{
				SPAce<TaxonomyRights> val2 = currentAcl[item2.PrincipalName];
				if (val2 == null)
				{
					GetPermissionDeleteXml(groupId, partitionId, item2, writer);
				}
			}
		}
		else
		{
			foreach (SPAce<TaxonomyRights> item3 in currentAcl)
			{
				GetPermissionAddOrEditXml(CommandAction.Add, partitionId, groupId, item3, writer);
			}
		}
		if (originalSiteCollectionIds != null)
		{
			foreach (Guid sharedSiteCollectionId in sharedSiteCollectionIds)
			{
				if (!originalSiteCollectionIds.Contains(sharedSiteCollectionId))
				{
					GetSiteCollectionPermissionAddOrEditXml(CommandAction.Add, partitionId, groupId, sharedSiteCollectionId, writer);
				}
			}
			{
				foreach (Guid originalSiteCollectionId in originalSiteCollectionIds)
				{
					if (!sharedSiteCollectionIds.Contains(originalSiteCollectionId))
					{
						GetSiteCollectionPermissionDeleteXml(groupId, partitionId, originalSiteCollectionId, writer);
					}
				}
				return;
			}
		}
		if (sharedSiteCollectionIds == null)
		{
			return;
		}
		foreach (Guid sharedSiteCollectionId2 in sharedSiteCollectionIds)
		{
			GetSiteCollectionPermissionAddOrEditXml(CommandAction.Add, partitionId, groupId, sharedSiteCollectionId2, writer);
		}
	}

	private static void GetPermissionXmlForSiteCollectionUrls(SharedUrlStringCollection originalSiteCollectionUrls, SharedUrlStringCollection sharedSiteCollectionUrls, Guid partitionId, int groupId, XmlWriter writer)
	{
		if (originalSiteCollectionUrls != null)
		{
			if (sharedSiteCollectionUrls != null)
			{
				foreach (string sharedSiteCollectionUrl in sharedSiteCollectionUrls)
				{
					if (!originalSiteCollectionUrls.Contains(sharedSiteCollectionUrl))
					{
						GetSiteCollectionPermissionAddOrEditXml(CommandAction.Add, partitionId, groupId, sharedSiteCollectionUrl, writer);
					}
				}
				{
					foreach (string originalSiteCollectionUrl in originalSiteCollectionUrls)
					{
						if (!sharedSiteCollectionUrls.Contains(originalSiteCollectionUrl))
						{
							GetSiteCollectionPermissionDeleteXml(groupId, partitionId, originalSiteCollectionUrl, writer);
						}
					}
					return;
				}
			}
			ULS.SendTraceTag(1110918u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "sharedSiteCollectionUrls is missing for partition {0} group {1}", partitionId, groupId);
		}
		else
		{
			if (sharedSiteCollectionUrls == null)
			{
				return;
			}
			foreach (string sharedSiteCollectionUrl2 in sharedSiteCollectionUrls)
			{
				GetSiteCollectionPermissionAddOrEditXml(CommandAction.Add, partitionId, groupId, sharedSiteCollectionUrl2, writer);
			}
		}
	}

	private static void GetPermissionAddOrEditXml(CommandAction actionType, Guid partitionId, int groupId, SPAce<TaxonomyRights> ace, XmlWriter writer)
	{
		GetGenericPermissionAddOrEditXml(actionType, partitionId, groupId, ace.PrincipalName, ace.DisplayName, XmlConvert.ToString((ulong)ace.GrantRightsMask), writer);
	}

	private static void GetPermissionDeleteXml(int groupId, Guid partitionId, SPAce<TaxonomyRights> ace, XmlWriter writer)
	{
		writer.WriteStartElement("P");
		writer.WriteAttributeString("a5", XmlConvert.ToString(2));
		writer.WriteAttributeString("a0", XmlConvert.ToString(partitionId));
		writer.WriteAttributeString("a1", XmlConvert.ToString(groupId));
		writer.WriteAttributeString("a2", ace.PrincipalName);
		writer.WriteEndElement();
	}

	private static void GetSiteCollectionPermissionAddOrEditXml(CommandAction actionType, Guid partitionId, int groupId, Guid siteCollectionId, XmlWriter writer)
	{
		GetGenericPermissionAddOrEditXml(actionType, partitionId, groupId, "SiteCollectionId:" + siteCollectionId.ToString(), "SiteCollectionId:" + siteCollectionId.ToString(), XmlConvert.ToString(0), writer);
	}

	private static void GetGenericPermissionAddOrEditXml(CommandAction actionType, Guid partitionId, int groupId, string principalName, string displayName, string rights, XmlWriter writer)
	{
		writer.WriteStartElement("P");
		writer.WriteAttributeString("a5", XmlConvert.ToString((int)actionType));
		writer.WriteAttributeString("a0", XmlConvert.ToString(partitionId));
		writer.WriteAttributeString("a1", XmlConvert.ToString(groupId));
		writer.WriteAttributeString("a2", principalName);
		writer.WriteAttributeString("a3", displayName);
		writer.WriteAttributeString("a4", rights);
		writer.WriteEndElement();
	}

	private static void GetSiteCollectionPermissionAddOrEditXml(CommandAction actionType, Guid partitionId, int groupId, string siteCollectionUrl, XmlWriter writer)
	{
		GetGenericPermissionAddOrEditXml(actionType, partitionId, groupId, "SiteCollectionUrl:" + siteCollectionUrl, "SiteCollectionUrl:" + siteCollectionUrl, XmlConvert.ToString(0), writer);
	}

	private static void GetSiteCollectionPermissionDeleteXml(int groupId, Guid partitionId, Guid siteCollectionId, XmlWriter writer)
	{
		GetGenericPermissionDeleteXml(groupId, partitionId, "SiteCollectionId:" + siteCollectionId.ToString(), writer);
	}

	private static void GetGenericPermissionDeleteXml(int groupId, Guid partitionId, string principalName, XmlWriter writer)
	{
		writer.WriteStartElement("P");
		writer.WriteAttributeString("a5", XmlConvert.ToString(2));
		writer.WriteAttributeString("a0", XmlConvert.ToString(partitionId));
		writer.WriteAttributeString("a1", XmlConvert.ToString(groupId));
		writer.WriteAttributeString("a2", principalName);
		writer.WriteEndElement();
	}

	private static void GetSiteCollectionPermissionDeleteXml(int groupId, Guid partitionId, string siteCollectionUrl, XmlWriter writer)
	{
		GetGenericPermissionDeleteXml(groupId, partitionId, "SiteCollectionUrl:" + siteCollectionUrl, writer);
	}

	private static void GetTermStoreLanguageCreateXml(int lcid, bool isDefault, Guid partitionId, XmlWriter writer)
	{
		writer.WriteStartElement("L");
		writer.WriteAttributeString("a5", XmlConvert.ToString(0));
		GetTermStoreLanguageCreateOrEditXml(lcid, isDefault, partitionId, writer);
		writer.WriteEndElement();
	}

	private static void GetTermStoreLanguageCreateOrEditXml(int lcid, bool isDefault, Guid partitionId, XmlWriter writer)
	{
		writer.WriteAttributeString("a58", XmlConvert.ToString(isDefault));
		writer.WriteAttributeString("a0", XmlConvert.ToString(partitionId));
		writer.WriteAttributeString("a59", XmlConvert.ToString(lcid));
	}

	private static void GetTermStoreLanguageDeleteXml(int lcid, Guid partitionId, XmlWriter writer)
	{
		writer.WriteStartElement("L");
		writer.WriteAttributeString("a5", XmlConvert.ToString(2));
		writer.WriteAttributeString("a0", XmlConvert.ToString(partitionId));
		writer.WriteAttributeString("a59", XmlConvert.ToString(lcid));
		writer.WriteEndElement();
	}

	private static void GetTermStoreLanguageEditXml(int lcid, bool isDefault, Guid partitionId, XmlWriter writer)
	{
		writer.WriteStartElement("L");
		writer.WriteAttributeString("a5", XmlConvert.ToString(1));
		GetTermStoreLanguageCreateOrEditXml(lcid, isDefault, partitionId, writer);
		writer.WriteEndElement();
	}

	private static void GetTermStoreEditXml(TermStoreSandboxItem item, Guid partitionId, XmlWriter writer)
	{
		GetTermStoreLanguagesXml(item, partitionId, writer);
		GetTermStorePermissionsXml(item, partitionId, writer);
	}

	private static void GetTermStorePermissionsXml(TermStoreSandboxItem item, Guid partitionId, XmlWriter writer)
	{
		SPAcl<TaxonomyRights> acl = item.SharedTermStore.Acl;
		SPAcl<TaxonomyRights> originalAcl = null;
		if (item.OriginalSharedTermStore != null)
		{
			originalAcl = item.OriginalSharedTermStore.Acl;
		}
		GetPermissionsXml(originalAcl, acl, null, null, partitionId, 0, writer);
	}

	private static void GetTermStoreLanguagesXml(TermStoreSandboxItem item, Guid partitionId, XmlWriter writer)
	{
		SharedTermStore originalSharedTermStore = item.OriginalSharedTermStore;
		SharedTermStore sharedTermStore = item.SharedTermStore;
		bool flag = false;
		if (originalSharedTermStore.DefaultLanguage != sharedTermStore.DefaultLanguage)
		{
			flag = true;
		}
		foreach (int languageId in sharedTermStore.LanguageIds)
		{
			if (!originalSharedTermStore.LanguageIds.Contains(languageId))
			{
				bool flag2 = languageId == sharedTermStore.DefaultLanguage;
				GetTermStoreLanguageCreateXml(languageId, flag2, partitionId, writer);
				if (flag2 && flag)
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			GetTermStoreLanguageEditXml(sharedTermStore.DefaultLanguage, isDefault: true, partitionId, writer);
			flag = false;
		}
		foreach (int languageId2 in originalSharedTermStore.LanguageIds)
		{
			if (!sharedTermStore.LanguageIds.Contains(languageId2))
			{
				GetTermStoreLanguageDeleteXml(languageId2, partitionId, writer);
			}
		}
		writer.Flush();
	}

	private static CommandAction GetSharedItemXml(SandboxItem item, Guid partitiondId, XmlWriter writer)
	{
		CommandAction commandAction;
		if ((item.OperationType & SandboxOperationType.Add) == SandboxOperationType.Add)
		{
			commandAction = CommandAction.Add;
			GetSharedItemAddCopyXml(item, commandAction, partitiondId, writer);
		}
		else if ((item.OperationType & SandboxOperationType.Copy) == SandboxOperationType.Copy)
		{
			commandAction = CommandAction.Copy;
			GetSharedItemAddCopyXml(item, commandAction, partitiondId, writer);
		}
		else if ((item.OperationType & SandboxOperationType.Move) == SandboxOperationType.Move && item.SharedItem is SharedTermSet)
		{
			commandAction = CommandAction.Move;
			GetSharedItemEditMoveXml(item, commandAction, partitiondId, writer);
		}
		else
		{
			commandAction = CommandAction.Edit;
			GetSharedItemEditMoveXml(item, commandAction, partitiondId, writer);
		}
		return commandAction;
	}

	private static void GetSharedItemAddCopyXml(SandboxItem item, CommandAction commandAction, Guid partitionId, XmlWriter writer)
	{
		writer.WriteAttributeString("a5", XmlConvert.ToString((int)commandAction));
		writer.WriteAttributeString("a6", XmlConvert.ToString(item.SharedItem.Id));
		writer.WriteAttributeString("a9", XmlConvert.ToString(item.SharedItem.UniqueId));
		writer.WriteAttributeString("a0", XmlConvert.ToString(partitionId));
		if (commandAction == CommandAction.Copy)
		{
			ULS.ShipAssertTag(825505899u, ULSCat.msoulscat_OSRV_Taxonomy, item.CopyFromItem != null);
			writer.WriteAttributeString("a10", XmlConvert.ToString(item.CopyFromItem.Id));
		}
	}

	private static void GetSharedItemDeleteXml(SandboxItem item, Guid partitionId, XmlWriter writer)
	{
		writer.WriteAttributeString("a5", XmlConvert.ToString(2));
		writer.WriteAttributeString("a6", XmlConvert.ToString(item.SharedItem.Id));
		writer.WriteAttributeString("a9", XmlConvert.ToString(item.SharedItem.UniqueId));
		writer.WriteAttributeString("a0", XmlConvert.ToString(partitionId));
		if (!item.IsXmlGenerated)
		{
			writer.WriteAttributeString("a8", XmlConvert.ToString(item.SharedItem.LastModifiedTime, XmlDateTimeSerializationMode.Utc));
		}
	}

	private static void GetSharedItemEditMoveXml(SandboxItem item, CommandAction commandAction, Guid partitionId, XmlWriter writer)
	{
		writer.WriteAttributeString("a5", XmlConvert.ToString((int)commandAction));
		writer.WriteAttributeString("a6", XmlConvert.ToString(item.SharedItem.Id));
		writer.WriteAttributeString("a0", XmlConvert.ToString(partitionId));
		if (!item.IsXmlGenerated)
		{
			writer.WriteAttributeString("a8", XmlConvert.ToString(item.SharedItem.LastModifiedTime, XmlDateTimeSerializationMode.Utc));
		}
	}

	private static void GetSharedItemMergeXml(SandboxItem item, Guid partitionId, XmlWriter writer)
	{
		writer.WriteAttributeString("a5", XmlConvert.ToString(5));
		writer.WriteAttributeString("a6", XmlConvert.ToString(item.SharedItem.Id));
		writer.WriteAttributeString("a9", XmlConvert.ToString(item.SharedItem.UniqueId));
		writer.WriteAttributeString("a0", XmlConvert.ToString(partitionId));
		if (!item.IsXmlGenerated)
		{
			writer.WriteAttributeString("a8", XmlConvert.ToString(item.SharedItem.LastModifiedTime, XmlDateTimeSerializationMode.Utc));
		}
	}

	private static void GetTermAddOrEditXml(SandboxItem item, Guid partitiondId, int keywordsTermSetId, XmlWriter writer, bool skipMembershipChanges, bool addToLog)
	{
		SharedTerm sharedTerm = item.SharedItem as SharedTerm;
		writer.WriteStartElement("T");
		CommandAction sharedItemXml = GetSharedItemXml(item, partitiondId, writer);
		writer.WriteAttributeString("a14", sharedTerm.Owner);
		writer.WriteAttributeString("a19", XmlConvert.ToString(sharedTerm.LastUsedTime, XmlDateTimeSerializationMode.Utc));
		writer.WriteAttributeString("a20", XmlConvert.ToString(sharedTerm.UseCount));
		writer.WriteAttributeString("a21", XmlConvert.ToString(sharedTerm.IsDeprecated));
		if (sharedTerm.Memberships.Count > 0)
		{
			SharedTermMembership sourceMembership = sharedTerm.GetSourceMembership();
			writer.WriteAttributeString("a17", XmlConvert.ToString(sourceMembership.IsAvailableForTagging));
			writer.WriteAttributeString("a67", sourceMembership.CustomSortOrder);
			writer.WriteAttributeString("a24", XmlConvert.ToString(sourceMembership.TermSetId));
			if (sourceMembership.PinSourceTermSetId != 0)
			{
				writer.WriteAttributeString("a74", XmlConvert.ToString(sourceMembership.PinSourceTermSetId));
			}
			if (sourceMembership.ParentTermId != 0)
			{
				writer.WriteAttributeString("a25", XmlConvert.ToString(sourceMembership.ParentTermId));
			}
			writer.WriteAttributeString("a26", XmlConvert.ToString(sourceMembership.IsSource));
			bool flag = IsTermDefaultLabelChanged(item);
			if (flag)
			{
				writer.WriteAttributeString("a27", XmlConvert.ToString(flag));
			}
			if (!addToLog)
			{
				writer.WriteAttributeString("a30", XmlConvert.ToString(addToLog));
			}
			EditedTermData editedTermData = new EditedTermData();
			if (sharedItemXml == CommandAction.Add && sharedTerm.DefaultLabels.Count == 1)
			{
				KeyValuePair<int, string> keyValuePair = sharedTerm.DefaultLabels.First();
				int key = keyValuePair.Key;
				string value = keyValuePair.Value;
				if (key != 0)
				{
					editedTermData.CheckedLcid = key;
					writer.WriteAttributeString("a33", XmlConvert.ToString(key));
					writer.WriteAttributeString("a32", value);
				}
			}
			GetTermDetailsXml(item, sharedItemXml, keywordsTermSetId, writer, addToLog, editedTermData);
		}
		if (!skipMembershipChanges)
		{
			GetTermSetMembershipXml(item, writer);
		}
		writer.WriteEndElement();
		writer.Flush();
	}

	private static void GetTermDetailsXml(SandboxItem item, CommandAction action, int keywordsTermSetId, XmlWriter writer, bool addToLog, EditedTermData editedData)
	{
		XmlWriter xmlWriter = writer;
		StringBuilder stringBuilder = null;
		try
		{
			if (action == CommandAction.Edit && addToLog)
			{
				stringBuilder = new StringBuilder();
				xmlWriter = XmlWriter.Create(stringBuilder);
				xmlWriter.WriteStartElement("r");
			}
			GetTermDescriptionsXml(item, xmlWriter, editedData);
			GetTermLabelsXml(item, keywordsTermSetId, xmlWriter, editedData);
			GetTermPropertiesXml(item, xmlWriter, editedData);
			if (action == CommandAction.Edit && addToLog)
			{
				xmlWriter.WriteEndElement();
				xmlWriter.Flush();
				writer.WriteAttributeString("a55", editedData.Serialize());
				string termDetailsInnerXml = GetTermDetailsInnerXml(stringBuilder);
				if (!string.IsNullOrEmpty(termDetailsInnerXml))
				{
					writer.WriteRaw(termDetailsInnerXml);
				}
			}
		}
		finally
		{
			if (xmlWriter != null && xmlWriter != writer)
			{
				xmlWriter.Close();
			}
		}
	}

	private static string GetTermDetailsInnerXml(StringBuilder builder)
	{
		string text = builder.ToString();
		string result = null;
		int num = text.IndexOf("<r>", StringComparison.OrdinalIgnoreCase);
		checked
		{
			if (num > 0)
			{
				int num2 = text.LastIndexOf("</r>", StringComparison.OrdinalIgnoreCase);
				if (num2 > num + "<r>".Length)
				{
					result = text.Substring(num + "<r>".Length, num2 - num - "<r>".Length);
				}
			}
			return result;
		}
	}

	private static void GetTermDeleteXml(SandboxItem item, Guid partitionId, XmlWriter writer)
	{
		SharedTerm sharedTerm = item.SharedItem as SharedTerm;
		if (!(item.OriginalSharedItem is SharedTerm sharedTerm2))
		{
			return;
		}
		foreach (int key in sharedTerm2.Memberships.Keys)
		{
			if (!sharedTerm.Memberships.ContainsKey(key))
			{
				writer.WriteStartElement("T");
				GetSharedItemDeleteXml(item, partitionId, writer);
				writer.WriteAttributeString("a24", XmlConvert.ToString(key));
				writer.WriteEndElement();
				writer.Flush();
			}
		}
	}

	private static void GetTermDescriptionsXml(SandboxItem item, XmlWriter writer, EditedTermData editedData)
	{
		SharedTerm sharedTerm = item.SharedItem as SharedTerm;
		SharedTerm sharedTerm2 = item.OriginalSharedItem as SharedTerm;
		if (sharedTerm2 != null)
		{
			Dictionary<int, string> unmatchedValuesFromFirstDictionary = null;
			FindNonMatchingPairs(sharedTerm2.Descriptions, sharedTerm.Descriptions, out unmatchedValuesFromFirstDictionary);
			foreach (KeyValuePair<int, string> item2 in unmatchedValuesFromFirstDictionary)
			{
				GetTermDescriptionDeleteXml(item2.Key, item2.Value, writer);
				editedData.AddLcidForChangedDescriptions(item2.Key);
			}
		}
		Dictionary<int, string> unmatchedValuesFromFirstDictionary2 = null;
		if (sharedTerm2 != null)
		{
			FindNonMatchingPairs(sharedTerm.Descriptions, sharedTerm2.Descriptions, out unmatchedValuesFromFirstDictionary2);
		}
		else
		{
			unmatchedValuesFromFirstDictionary2 = sharedTerm.Descriptions;
		}
		foreach (KeyValuePair<int, string> item3 in unmatchedValuesFromFirstDictionary2)
		{
			GetTermDescriptionCreateXml(item3.Key, item3.Value, writer);
			editedData.AddLcidForChangedDescriptions(item3.Key);
		}
	}

	private static void GetPropertiesXml(int? termSetId, Dictionary<string, string> originalCustomProperties, Dictionary<string, string> newCustomProperties, XmlWriter writer, out List<string> editedPropertyList)
	{
		editedPropertyList = new List<string>();
		if (originalCustomProperties != null)
		{
			Dictionary<string, string> unmatchedValuesFromFirstDictionary = null;
			if (newCustomProperties != null)
			{
				FindNonMatchingPairs(originalCustomProperties, newCustomProperties, out unmatchedValuesFromFirstDictionary);
			}
			else
			{
				unmatchedValuesFromFirstDictionary = originalCustomProperties;
			}
			if (unmatchedValuesFromFirstDictionary != null)
			{
				foreach (KeyValuePair<string, string> item in unmatchedValuesFromFirstDictionary)
				{
					GetTermSetItemPropertyDeleteXml(termSetId, item.Key, writer);
					if (editedPropertyList != null && !editedPropertyList.Contains(item.Key))
					{
						editedPropertyList.Add(item.Key);
					}
				}
			}
		}
		Dictionary<string, string> unmatchedValuesFromFirstDictionary2 = null;
		if (originalCustomProperties != null && newCustomProperties != null)
		{
			FindNonMatchingPairs(newCustomProperties, originalCustomProperties, out unmatchedValuesFromFirstDictionary2);
		}
		else if (newCustomProperties != null)
		{
			unmatchedValuesFromFirstDictionary2 = newCustomProperties;
		}
		if (unmatchedValuesFromFirstDictionary2 == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item2 in unmatchedValuesFromFirstDictionary2)
		{
			GetTermSetItemPropertyCreateXml(termSetId, item2.Key, item2.Value, writer);
			if (editedPropertyList != null && !editedPropertyList.Contains(item2.Key))
			{
				editedPropertyList.Add(item2.Key);
			}
		}
	}

	private static void GetLocalPropertiesXml(SandboxItem item, int termSetId, Dictionary<string, string> originalCustomProperties, Dictionary<string, string> newCustomProperties, XmlWriter writer, EditedTermData editedData)
	{
		List<string> editedPropertyList = null;
		GetPropertiesXml(termSetId, originalCustomProperties, newCustomProperties, writer, out editedPropertyList);
		if (editedPropertyList != null && editedPropertyList.Count > 0)
		{
			editedData.GetChangedLocalCustomProperties(item.Sandbox.GetTermSetUniqueId(termSetId)).AddRange(editedPropertyList);
		}
	}

	private static void GetTermSetItemPropertiesXml(SandboxItem item, XmlWriter writer, EditedTermData editedData)
	{
		SharedTermSetItem sharedTermSetItem = item.SharedItem as SharedTermSetItem;
		GetPropertiesXml(null, (item.OriginalSharedItem as SharedTermSetItem)?.CustomProperties, sharedTermSetItem?.CustomProperties, writer, out var editedPropertyList);
		if (editedData != null && editedPropertyList != null && editedPropertyList.Count > 0)
		{
			editedData.ChangedCustomProperties.AddRange(editedPropertyList);
		}
	}

	private static void GetTermPropertiesXml(SandboxItem item, XmlWriter writer, EditedTermData editedData)
	{
		GetTermSetItemPropertiesXml(item, writer, editedData);
		SharedTerm sharedTerm = item.SharedItem as SharedTerm;
		SharedTerm sharedTerm2 = item.OriginalSharedItem as SharedTerm;
		if (sharedTerm != null)
		{
			foreach (int key in sharedTerm.Memberships.Keys)
			{
				Dictionary<string, string> originalCustomProperties = null;
				if (sharedTerm2 != null && sharedTerm2.Memberships.ContainsKey(key))
				{
					originalCustomProperties = sharedTerm2.Memberships[key].LocalCustomProperties;
				}
				GetLocalPropertiesXml(item, key, originalCustomProperties, sharedTerm.Memberships[key].LocalCustomProperties, writer, editedData);
			}
		}
		if (sharedTerm2 == null)
		{
			return;
		}
		foreach (int key2 in sharedTerm2.Memberships.Keys)
		{
			if (sharedTerm == null || !sharedTerm.Memberships.ContainsKey(key2))
			{
				GetLocalPropertiesXml(item, key2, sharedTerm2.Memberships[key2].LocalCustomProperties, null, writer, editedData);
			}
		}
	}

	private static void GetTermLabelsXml(SandboxItem item, int keywordsTermSetId, XmlWriter writer, EditedTermData editedData)
	{
		SharedTerm sharedTerm = item.SharedItem as SharedTerm;
		SharedTerm sharedTerm2 = item.OriginalSharedItem as SharedTerm;
		if (sharedTerm2 != null)
		{
			Dictionary<int, string> unmatchedValuesFromFirstDictionary = null;
			FindNonMatchingPairs(sharedTerm2.DefaultLabels, sharedTerm.DefaultLabels, out unmatchedValuesFromFirstDictionary);
			foreach (KeyValuePair<int, string> item2 in unmatchedValuesFromFirstDictionary)
			{
				GetTermLabelDeleteXml(item2.Key, item2.Value, writer);
				editedData.AddLcidForChanagedLabels(item2.Key);
			}
		}
		if (sharedTerm2 != null)
		{
			foreach (int key in sharedTerm2.NonDefaultLabels.Keys)
			{
				if (!sharedTerm.NonDefaultLabels.ContainsKey(key))
				{
					foreach (string item3 in sharedTerm2.NonDefaultLabels[key])
					{
						GetTermLabelDeleteXml(key, item3, writer);
						editedData.AddLcidForChanagedLabels(key);
					}
					continue;
				}
				foreach (string item4 in sharedTerm2.NonDefaultLabels[key])
				{
					if (!CommonUtilities.ContainsString(sharedTerm.NonDefaultLabels[key], item4, StringComparison.Ordinal))
					{
						GetTermLabelDeleteXml(key, item4, writer);
						editedData.AddLcidForChanagedLabels(key);
					}
				}
			}
		}
		Dictionary<int, string> unmatchedValuesFromFirstDictionary2 = null;
		if (sharedTerm2 != null)
		{
			FindNonMatchingPairs(sharedTerm.DefaultLabels, sharedTerm2.DefaultLabels, out unmatchedValuesFromFirstDictionary2);
		}
		else
		{
			unmatchedValuesFromFirstDictionary2 = sharedTerm.DefaultLabels;
		}
		bool isKeyword = false;
		if (sharedTerm.Memberships.Count > 0)
		{
			isKeyword = sharedTerm.Memberships.ContainsKey(keywordsTermSetId);
		}
		foreach (KeyValuePair<int, string> item5 in unmatchedValuesFromFirstDictionary2)
		{
			GetTermLabelCreateXml(item5.Key, item5.Value, isDefault: true, isKeyword, writer, editedData.CheckedLcid == item5.Key);
			editedData.AddLcidForChanagedLabels(item5.Key);
		}
		foreach (int key2 in sharedTerm.NonDefaultLabels.Keys)
		{
			if (sharedTerm2 != null)
			{
				if (!sharedTerm2.NonDefaultLabels.ContainsKey(key2))
				{
					foreach (string item6 in sharedTerm.NonDefaultLabels[key2])
					{
						GetTermLabelCreateXml(key2, item6, isDefault: false, isKeyword: false, writer);
						editedData.AddLcidForChanagedLabels(key2);
					}
					continue;
				}
				foreach (string item7 in sharedTerm.NonDefaultLabels[key2])
				{
					if (!CommonUtilities.ContainsString(sharedTerm2.NonDefaultLabels[key2], item7, StringComparison.Ordinal))
					{
						GetTermLabelCreateXml(key2, item7, isDefault: false, isKeyword: false, writer);
						editedData.AddLcidForChanagedLabels(key2);
					}
				}
				continue;
			}
			foreach (string item8 in sharedTerm.NonDefaultLabels[key2])
			{
				GetTermLabelCreateXml(key2, item8, isDefault: false, isKeyword: false, writer);
				editedData.AddLcidForChanagedLabels(key2);
			}
		}
	}

	private static bool IsTermDefaultLabelChanged(SandboxItem item)
	{
		SharedTerm sharedTerm = item.SharedItem as SharedTerm;
		SharedTerm sharedTerm2 = item.OriginalSharedItem as SharedTerm;
		Dictionary<int, string> unmatchedValuesFromFirstDictionary = null;
		bool flag = false;
		if (sharedTerm2 != null)
		{
			FindNonMatchingPairs(sharedTerm.DefaultLabels, sharedTerm2.DefaultLabels, out unmatchedValuesFromFirstDictionary);
			flag = unmatchedValuesFromFirstDictionary.Count > 0;
			if (!flag)
			{
				FindNonMatchingPairs(sharedTerm2.DefaultLabels, sharedTerm.DefaultLabels, out unmatchedValuesFromFirstDictionary);
				flag = unmatchedValuesFromFirstDictionary.Count > 0;
			}
		}
		return flag;
	}

	private static void GetTermDescriptionCreateXml(int lcid, string description, XmlWriter writer)
	{
		writer.WriteStartElement("TD");
		writer.WriteAttributeString("a5", XmlConvert.ToString(0));
		writer.WriteAttributeString("a11", description);
		writer.WriteAttributeString("a33", XmlConvert.ToString(lcid));
		writer.WriteEndElement();
	}

	private static void GetTermDescriptionDeleteXml(int lcid, string description, XmlWriter writer)
	{
		writer.WriteStartElement("TD");
		writer.WriteAttributeString("a5", XmlConvert.ToString(2));
		writer.WriteAttributeString("a11", description);
		writer.WriteAttributeString("a33", XmlConvert.ToString(lcid));
		writer.WriteEndElement();
	}

	private static void GetTermSetItemPropertyCreateXml(int? termSetId, string propertyName, string propertyValue, XmlWriter writer)
	{
		writer.WriteStartElement("TP");
		writer.WriteAttributeString("a5", XmlConvert.ToString(0));
		if (termSetId.HasValue)
		{
			writer.WriteAttributeString("a24", XmlConvert.ToString(termSetId.Value));
		}
		writer.WriteAttributeString("a37", propertyName);
		writer.WriteAttributeString("a38", propertyValue);
		writer.WriteEndElement();
	}

	private static void GetTermSetItemPropertyDeleteXml(int? termSetId, string propertyName, XmlWriter writer)
	{
		writer.WriteStartElement("TP");
		writer.WriteAttributeString("a5", XmlConvert.ToString(2));
		if (termSetId.HasValue)
		{
			writer.WriteAttributeString("a24", XmlConvert.ToString(termSetId.Value));
		}
		writer.WriteAttributeString("a37", propertyName);
		writer.WriteEndElement();
	}

	private static void GetTermLabelCreateXml(int lcid, string label, bool isDefault, bool isKeyword, XmlWriter writer)
	{
		GetTermLabelCreateXml(lcid, label, isDefault, isKeyword, writer, skipDuplicateCheck: false);
	}

	private static void GetTermLabelCreateXml(int lcid, string label, bool isDefault, bool isKeyword, XmlWriter writer, bool skipDuplicateCheck)
	{
		writer.WriteStartElement("TL");
		writer.WriteAttributeString("a5", XmlConvert.ToString(0));
		writer.WriteAttributeString("a31", XmlConvert.ToString(isDefault));
		writer.WriteAttributeString("a32", label);
		writer.WriteAttributeString("a33", XmlConvert.ToString(lcid));
		writer.WriteAttributeString("a35", XmlConvert.ToString(isKeyword));
		if (skipDuplicateCheck)
		{
			writer.WriteAttributeString("a75", XmlConvert.ToString(skipDuplicateCheck));
		}
		writer.WriteEndElement();
	}

	private static void GetTermLabelDeleteXml(int lcid, string label, XmlWriter writer)
	{
		writer.WriteStartElement("TL");
		writer.WriteAttributeString("a5", XmlConvert.ToString(2));
		writer.WriteAttributeString("a32", label);
		writer.WriteAttributeString("a33", XmlConvert.ToString(lcid));
		writer.WriteEndElement();
	}

	private static void GetTermMergeXml(SandboxItem item, Guid partitiondId, int keywordsTermSetId, XmlWriter writer)
	{
		_ = item.OriginalSharedItem;
		writer.WriteStartElement("T");
		GetSharedItemMergeXml(item, partitiondId, writer);
		writer.WriteAttributeString("a28", XmlConvert.ToString(item.MergeToItem.SharedItem.Id));
		writer.WriteEndElement();
		writer.Flush();
		SandboxItem sandboxItem = item.MergeToItem.GetSandboxItem();
		sandboxItem.IsXmlGenerated = true;
		GetTermAddOrEditXml(sandboxItem, partitiondId, keywordsTermSetId, writer, skipMembershipChanges: true, addToLog: false);
	}

	private static void GetTermSetAddOrEditXml(SandboxItem item, Guid partitionId, XmlWriter writer)
	{
		SharedTermSet sharedTermSet = item.SharedItem as SharedTermSet;
		writer.WriteStartElement("TS");
		GetSharedItemXml(item, partitionId, writer);
		writer.WriteAttributeString("a12", sharedTermSet.AllNames);
		writer.WriteAttributeString("a11", sharedTermSet.Description);
		writer.WriteAttributeString("a15", XmlConvert.ToString((int)sharedTermSet.Type));
		writer.WriteAttributeString("a16", XmlConvert.ToString(sharedTermSet.IsOpen));
		writer.WriteAttributeString("a17", XmlConvert.ToString(sharedTermSet.IsAvailableForTagging));
		writer.WriteAttributeString("a18", sharedTermSet.Stakeholders);
		writer.WriteAttributeString("a68", sharedTermSet.Contact);
		writer.WriteAttributeString("a1", XmlConvert.ToString(sharedTermSet.GroupId));
		writer.WriteAttributeString("a14", sharedTermSet.Owner);
		writer.WriteAttributeString("a67", sharedTermSet.CustomSortOrder);
		GetTermSetItemPropertiesXml(item, writer, null);
		writer.WriteEndElement();
		writer.Flush();
	}

	private static void GetTermSetDeleteXml(SandboxItem item, Guid partitionId, XmlWriter writer)
	{
		writer.WriteStartElement("TS");
		GetSharedItemDeleteXml(item, partitionId, writer);
		writer.WriteEndElement();
		writer.Flush();
	}

	private static void GetTermSetMembershipXml(SandboxItem item, XmlWriter writer)
	{
		SharedTerm sharedTerm = item.SharedItem as SharedTerm;
		if (item.OriginalSharedItem is SharedTerm sharedTerm2)
		{
			bool flag = (item.OperationType & SandboxOperationType.Move) == SandboxOperationType.Move;
			SharedTermMembership sharedTermMembership = null;
			SharedTermMembership sharedTermMembership2 = null;
			foreach (int key in sharedTerm.Memberships.Keys)
			{
				SharedTermMembership sharedTermMembership3 = sharedTerm.Memberships[key];
				if (!sharedTerm2.Memberships.ContainsKey(key))
				{
					if (flag)
					{
						sharedTermMembership2 = sharedTermMembership3;
					}
					else
					{
						GetTermSetMembershipCreateXml(sharedTermMembership3, writer, skipSource: false);
					}
					continue;
				}
				SharedTermMembership sharedTermMembership4 = sharedTerm.Memberships[key];
				SharedTermMembership sharedTermMembership5 = sharedTerm2.Memberships[key];
				if (sharedTermMembership4.IsAvailableForTagging != sharedTermMembership5.IsAvailableForTagging || sharedTermMembership4.CustomSortOrder != sharedTermMembership5.CustomSortOrder || sharedTermMembership4.ParentTermId != sharedTermMembership5.ParentTermId || sharedTermMembership4.PinSourceTermSetId != sharedTermMembership5.PinSourceTermSetId || (sharedTermMembership4.IsSource && sharedTermMembership4.IsSource != sharedTermMembership5.IsSource))
				{
					GetTermSetMembershipEditXml(sharedTermMembership3, writer);
				}
			}
			foreach (int key2 in sharedTerm2.Memberships.Keys)
			{
				if (!sharedTerm.Memberships.ContainsKey(key2))
				{
					SharedTermMembership sharedTermMembership6 = sharedTerm2.Memberships[key2];
					if (flag)
					{
						sharedTermMembership = sharedTermMembership6;
					}
					else
					{
						GetTermSetMembershipDeleteXml(sharedTermMembership6, writer);
					}
				}
			}
			if (flag && sharedTermMembership2 != null && sharedTermMembership != null)
			{
				GetTermSetMembershipMoveXml(sharedTermMembership2, sharedTermMembership, writer);
			}
			return;
		}
		foreach (int key3 in sharedTerm.Memberships.Keys)
		{
			SharedTermMembership termMembership = sharedTerm.Memberships[key3];
			GetTermSetMembershipCreateXml(termMembership, writer, skipSource: true);
		}
	}

	private static void GetTermSetMembershipCreateXml(SharedTermMembership termMembership, XmlWriter writer, bool skipSource)
	{
		if (!termMembership.IsSource || !skipSource)
		{
			writer.WriteStartElement("TM");
			GetTermSetMembershipCommonXml(termMembership, writer, CommandAction.Add);
			writer.WriteEndElement();
		}
	}

	private static void GetTermSetMembershipDeleteXml(SharedTermMembership termMembership, XmlWriter writer)
	{
		writer.WriteStartElement("TM");
		writer.WriteAttributeString("a5", XmlConvert.ToString(2));
		writer.WriteAttributeString("a24", XmlConvert.ToString(termMembership.TermSetId));
		if (termMembership.ParentTermId != 0)
		{
			writer.WriteAttributeString("a25", XmlConvert.ToString(termMembership.ParentTermId));
		}
		writer.WriteEndElement();
	}

	private static void GetTermSetMembershipCommonXml(SharedTermMembership termMembership, XmlWriter writer, CommandAction commandAction)
	{
		writer.WriteAttributeString("a5", XmlConvert.ToString((int)commandAction));
		writer.WriteAttributeString("a24", XmlConvert.ToString(termMembership.TermSetId));
		if (termMembership.ParentTermId != 0)
		{
			writer.WriteAttributeString("a25", XmlConvert.ToString(termMembership.ParentTermId));
		}
		writer.WriteAttributeString("a17", XmlConvert.ToString(termMembership.IsAvailableForTagging));
		writer.WriteAttributeString("a67", termMembership.CustomSortOrder);
		writer.WriteAttributeString("a26", XmlConvert.ToString(termMembership.IsSource));
		if (termMembership.PinSourceTermSetId != 0)
		{
			writer.WriteAttributeString("a74", XmlConvert.ToString(termMembership.PinSourceTermSetId));
		}
	}

	private static void GetTermSetMembershipEditXml(SharedTermMembership termMembership, XmlWriter writer)
	{
		writer.WriteStartElement("TM");
		GetTermSetMembershipCommonXml(termMembership, writer, CommandAction.Edit);
		writer.WriteEndElement();
	}

	private static void GetTermSetMembershipMoveXml(SharedTermMembership termMembership, SharedTermMembership originalMembershp, XmlWriter writer)
	{
		writer.WriteStartElement("TM");
		GetTermSetMembershipCommonXml(termMembership, writer, CommandAction.Move);
		writer.WriteAttributeString("a46", XmlConvert.ToString(originalMembershp.TermSetId));
		writer.WriteAttributeString("a47", XmlConvert.ToString(originalMembershp.ParentTermId));
		writer.WriteEndElement();
	}

	private static void GetTermSetXml(SandboxItem item, Guid partitionId, XmlWriter writer)
	{
		if (item.OperationType != SandboxOperationType.MembershipChange && item.OperationType != SandboxOperationType.None)
		{
			if ((item.OperationType & SandboxOperationType.Delete) == SandboxOperationType.Delete)
			{
				GetTermSetDeleteXml(item, partitionId, writer);
			}
			else
			{
				GetTermSetAddOrEditXml(item, partitionId, writer);
			}
		}
	}

	private static void GetTermXml(SandboxItem item, Guid partitionId, int keywordTermSetId, XmlWriter writer)
	{
		if (item.OperationType != SandboxOperationType.MembershipChange && item.OperationType != SandboxOperationType.None)
		{
			if ((item.OperationType & SandboxOperationType.Delete) == SandboxOperationType.Delete)
			{
				GetTermDeleteXml(item, partitionId, writer);
			}
			else if ((item.OperationType & SandboxOperationType.Merge) == SandboxOperationType.Merge)
			{
				GetTermMergeXml(item, partitionId, keywordTermSetId, writer);
			}
			else
			{
				GetTermAddOrEditXml(item, partitionId, keywordTermSetId, writer, skipMembershipChanges: false, addToLog: true);
			}
		}
	}
}
