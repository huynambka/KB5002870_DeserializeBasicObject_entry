using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

internal sealed class RelationshipListUtility
{
	internal const string VariationRootWebGroupID = "F68A02C8-2DCC-4894-B67D-BBAED5A066F9";

	internal static readonly Guid VariationRootWebGroupGuid = new Guid("F68A02C8-2DCC-4894-B67D-BBAED5A066F9");

	internal static SPList GetRelationshipList(SPWeb rootWeb)
	{
		CommonUtilities.ConfirmNotNull(rootWeb, "rootWeb");
		SPList list = null;
		CommonUtilities.TryGetListByUrl(rootWeb, "Relationships List", out list);
		return list;
	}

	internal static SPListItem AddRelationshipListEntry(SPWeb rootWeb, Guid guid, string objectUrl, string parentUrl, RelationshipType type, string sourcePageVersion, Guid variationLabelId, VariationCreationStatus status)
	{
		ULS.SendTraceTag(1651914101u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "CachedVariationSettings::AddRelationshipListEntry() guid = {0}, objectUrl = {1}, parentUrl = {2}, sourcePageVersion = {3}.", guid.ToString(), objectUrl, parentUrl, sourcePageVersion);
		SPList relationshipList = GetRelationshipList(rootWeb);
		return AddRelationshipListEntry(relationshipList, guid, objectUrl, parentUrl, sourcePageVersion, type, status, variationLabelId);
	}

	internal static SPListItem AddRelationshipListEntry(SPList relationshipList, Guid groupId, RelationshipType type)
	{
		return AddRelationshipListEntry(relationshipList, groupId, null, null, type);
	}

	internal static SPListItem AddRelationshipListEntry(SPList relationshipList, Guid groupId, string objectUrl, string parentUrl, RelationshipType type)
	{
		return AddRelationshipListEntry(relationshipList, groupId, objectUrl, parentUrl, string.Empty, type);
	}

	internal static SPListItem AddRelationshipListEntry(SPList relationshipList, Guid groupId, string objectUrl, string parentUrl, string sourcePageVersion, RelationshipType type)
	{
		return AddRelationshipListEntry(relationshipList, groupId, objectUrl, parentUrl, sourcePageVersion, type, VariationCreationStatus.Completed, Guid.Empty);
	}

	internal static SPListItem AddPendingRelationshipListEntry(SPSite site, Guid groupId, Guid variationLabelGuid, RelationshipType type, bool isCreateHierarchies)
	{
		VariationCreationStatus status = (isCreateHierarchies ? VariationCreationStatus.PendingCreateHierarchies : VariationCreationStatus.Pending);
		ULS.SendTraceTag(74008u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "CachedVariationSettings::AddPendingRelationshipListEntry() siteUrl = {0} groupId = {1}, variationLabelGuid = {2}, type = {3}", site.Url, groupId, variationLabelGuid, type.ToString());
		return AddRelationshipListEntry(GetRelationshipList(site.RootWeb), groupId, null, null, string.Empty, type, status, variationLabelGuid);
	}

	internal static string GetRelationshipListEntryWithGroupIdAndVariationLabel(SPSite site, Guid groupId, Guid variationLabelGuid, out VariationCreationStatus status)
	{
		status = VariationCreationStatus.Invalid;
		string empty = string.Empty;
		SPListItem relationshipEntryWithGroupIdAndVariationLabelId = GetRelationshipEntryWithGroupIdAndVariationLabelId(GetRelationshipList(site.RootWeb), groupId, variationLabelGuid);
		if (relationshipEntryWithGroupIdAndVariationLabelId == null)
		{
			ULS.SendTraceTag(74009u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "RelationshipsUtility::GetRelationshipListEntryWithGroupIdAndVariationLabel() Specified entry was not found: siteUrl = {0} groupId = {1}, variationLabelGuid = {2}", site.Url, groupId, variationLabelGuid);
			return empty;
		}
		object obj = ((SPItem)relationshipEntryWithGroupIdAndVariationLabelId)["Status"];
		if (obj != null && obj is int)
		{
			status = (VariationCreationStatus)(int)obj;
		}
		empty = GetObjectUrlInServerRelativeForm(relationshipEntryWithGroupIdAndVariationLabelId);
		ULS.SendTraceTag(74010u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "CachedVariationSettings::GetRelationshipListEntryWithGroupIdAndVariationLabel() Entry found for groupId = {0}, variationLabelGuid = {1}, with url {2}", groupId, variationLabelGuid, empty);
		return empty;
	}

	internal static SPListItem GetRelationshipEntryWithGroupIdAndVariationLabelId(SPList relationshipList, Guid groupId, Guid variationLabelGuid)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		bool flag = false;
		ULS.SendTraceTag(74011u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "CachedVariationSettings::GetRelationshipEntryWithGroupIdAndVariationLabelId() For relationshipList = {0}. This method does not use the objectUrl but uses variationLabelGuid. groupId = {1}, variationLabelGuid = {2}", relationshipList.RootFolder.Url, groupId, variationLabelGuid);
		SPListItem result = null;
		SPListItemCollection relationshipListEntriesWithGroupId = GetRelationshipListEntriesWithGroupId(relationshipList, groupId);
		if (relationshipListEntriesWithGroupId != null && ((SPBaseCollection)relationshipListEntriesWithGroupId).Count > 0)
		{
			Guid guid = Guid.Empty;
			foreach (SPListItem item in (SPBaseCollection)relationshipListEntriesWithGroupId)
			{
				SPListItem val = item;
				if (((SPItem)val)["Label"] != null)
				{
					string text = ((SPItem)val)["Label"].ToString();
					try
					{
						guid = new Guid(text);
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(74012u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "CachedVariationSettings::GetRelationshipEntryWithGroupIdAndVariationLabelId() Invalid RelationshipListEntryLabelIdDisplayName for relationship item = '{3}', obtained labelId = '{4}' .For relationshipList = {0}. groupId = {1}, variationLabelGuid = {2}", relationshipList.RootFolder.Url, groupId, variationLabelGuid, val.Url, text);
					}
					if (variationLabelGuid == guid)
					{
						result = val;
						flag = true;
						break;
					}
				}
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(74013u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "CachedVariationSettings::GetRelationshipEntryWithGroupIdAndVariationLabelId() For relationshipList = {0}. groupId = {1}, variationLabelGuid = {2}. Relationship entry not found", relationshipList.RootFolder.Url, groupId, variationLabelGuid);
		}
		return result;
	}

	internal static SPListItem UpdatePendingRelationshipEntry(SPSite site, Guid groupId, Guid variationLabelGuid, string objectUrl, string parentUrl, RelationshipType type, VariationCreationStatus status)
	{
		SPList relationshipList = GetRelationshipList(site.RootWeb);
		SPListItem relationshipEntryWithGroupIdAndVariationLabelId = GetRelationshipEntryWithGroupIdAndVariationLabelId(relationshipList, groupId, variationLabelGuid);
		if (relationshipEntryWithGroupIdAndVariationLabelId != null)
		{
			VariationCreationStatus variationCreationStatus = VariationCreationStatus.Invalid;
			RelationshipType relationshipType = RelationshipType.Invalid;
			object obj = ((SPItem)relationshipEntryWithGroupIdAndVariationLabelId)["Status"];
			if (obj != null && obj is int)
			{
				variationCreationStatus = (VariationCreationStatus)(int)obj;
			}
			object obj2 = ((SPItem)relationshipEntryWithGroupIdAndVariationLabelId)["EntryType"];
			if (obj2 != null && obj2 is int)
			{
				relationshipType = (RelationshipType)(int)obj2;
			}
			if (variationCreationStatus != VariationCreationStatus.Pending && variationCreationStatus != VariationCreationStatus.PendingCreateHierarchies)
			{
				ULS.SendTraceTag(74014u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "CachedVariationSettings::UpdatePendingRelationshipEntry() Failed. Incorrect Relationship status.Expected Relationship status = {6}, Actual Relationship status = {7} siteUrl = {0}. groupId = {1}, variationLabelGuid = {2}. Relationship updated. New values : status = {3}, objectUrl = {4}, parentUrl = {5}", site.Url, groupId, variationLabelGuid, status.ToString(), string.IsNullOrEmpty(objectUrl) ? "null" : objectUrl, string.IsNullOrEmpty(parentUrl) ? "null" : parentUrl, VariationCreationStatus.Pending.ToString(), variationCreationStatus.ToString());
				if (variationCreationStatus == VariationCreationStatus.Completed)
				{
					return relationshipEntryWithGroupIdAndVariationLabelId;
				}
				throw new ArgumentException("status");
			}
			if (relationshipType != type)
			{
				ULS.SendTraceTag(74015u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "CachedVariationSettings::UpdatePendingRelationshipEntry() Failed. Incorrect Relationship type. Expected Relationship type = {6}, Actual Relationship type = {7} siteUrl = {0}. groupId = {1}, variationLabelGuid = {2}. Relationship updated. New values : status = {3}, objectUrl = {4}, parentUrl = {5}", site.Url, groupId, variationLabelGuid, status.ToString(), string.IsNullOrEmpty(objectUrl) ? "null" : objectUrl, string.IsNullOrEmpty(parentUrl) ? "null" : parentUrl, VariationCreationStatus.Pending.ToString(), variationCreationStatus.ToString());
				throw new ArgumentException("type");
			}
			if (objectUrl != null)
			{
				((SPItem)relationshipEntryWithGroupIdAndVariationLabelId)["ObjectID"] = objectUrl;
			}
			if (parentUrl != null)
			{
				((SPItem)relationshipEntryWithGroupIdAndVariationLabelId)["ParentAreaID"] = parentUrl;
			}
			((SPItem)relationshipEntryWithGroupIdAndVariationLabelId)["Status"] = (int)status;
			((SPItem)relationshipEntryWithGroupIdAndVariationLabelId).Update();
			ULS.SendTraceTag(74016u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "CachedVariationSettings::UpdatePendingRelationshipEntry() For siteUrl = {0}. groupId = {1}, variationLabelGuid = {2}. Relationship updated. New values : status = {3}, objectUrl = {4}, parentUrl = {5}", site.Url, groupId, variationLabelGuid, status.ToString(), string.IsNullOrEmpty(objectUrl) ? "null" : objectUrl, string.IsNullOrEmpty(parentUrl) ? "null" : parentUrl);
		}
		else
		{
			ULS.SendTraceTag(74017u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "CachedVariationSettings::UpdatePendingRelationshipEntry() For siteUrl = {0}. groupId = {1}, variationLabelGuid = {2}. Relationship entry not found.", site.Url, groupId, variationLabelGuid);
		}
		return relationshipEntryWithGroupIdAndVariationLabelId;
	}

	internal static SPListItem AddRelationshipListEntry(SPList relationshipList, Guid groupId, string objectUrl, string parentUrl, string sourcePageVersion, RelationshipType type, VariationCreationStatus status, Guid variationLabelGuid)
	{
		CommonUtilities.ConfirmNotNull(relationshipList, "relationshipList");
		SPListItem val = null;
		if (objectUrl != null)
		{
			val = GetRelationshipListEntryWithGroupIdAndObjectUrl(relationshipList, groupId.ToString(), objectUrl);
		}
		else if (variationLabelGuid != Guid.Empty && groupId != Guid.Empty)
		{
			val = GetRelationshipEntryWithGroupIdAndVariationLabelId(relationshipList, groupId, variationLabelGuid);
		}
		if (val == null)
		{
			val = relationshipList.AddItem();
		}
		else
		{
			object obj = ((SPItem)val)["Status"];
			if (obj != null && obj is VariationCreationStatus variationCreationStatus && variationCreationStatus != status && variationCreationStatus == VariationCreationStatus.Completed)
			{
				ULS.SendTraceTag(74018u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "CachedVariationSettings::AddRelationshipListEntry(): Entry found for Url = {0} groupId = {1}, variationLabelGuid = {2}, type = {3}. Entry will not be created", string.IsNullOrEmpty(objectUrl) ? string.Empty : objectUrl, groupId, variationLabelGuid, type.ToString());
				return val;
			}
		}
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			RootProvisioner.EnsureV5VariationsFields(relationshipList.Fields);
		}
		((SPItem)val)["GroupGuid"] = groupId;
		((SPItem)val)["Deleted"] = false;
		((SPItem)val)["LastPropagatedSourcePageVersion"] = sourcePageVersion;
		((SPItem)val)["EntryType"] = (int)type;
		((SPItem)val)["Status"] = (int)status;
		((SPItem)val)["Label"] = variationLabelGuid;
		if (objectUrl != null)
		{
			((SPItem)val)["ObjectID"] = objectUrl;
		}
		if (parentUrl != null)
		{
			((SPItem)val)["ParentAreaID"] = parentUrl;
		}
		((SPItem)val).Update();
		return val;
	}

	private static SPQuery GetSPQueryOnGroupId(string groupId)
	{
		SPQuery camlQuery = CamlHelper.GetCamlQuery(CamlQueryHelper.OperationType.Eq, "GroupGuid", (SPFieldType)14, groupId, CamlHelper.BuiltInOrderBy.NVPField);
		camlQuery.RowLimit = 200u;
		return camlQuery;
	}

	private static SPQuery GetSPQueryOnLabelId(Guid labelId)
	{
		SPQuery camlQuery = CamlHelper.GetCamlQuery(CamlQueryHelper.OperationType.Eq, "Label", (SPFieldType)14, labelId.ToString(), CamlHelper.BuiltInOrderBy.NVPField);
		camlQuery.RowLimit = 200u;
		return camlQuery;
	}

	internal static bool CreateHierarchyComplete(SPSite site, Guid variationItemGuid)
	{
		bool result = false;
		SPQuery sPQueryForPendingCreateHierarchyEntries = GetSPQueryForPendingCreateHierarchyEntries(variationItemGuid);
		SPList relationshipList = GetRelationshipList(site.RootWeb);
		SPListItemCollection items = relationshipList.GetItems(sPQueryForPendingCreateHierarchyEntries);
		if (((SPBaseCollection)items).Count == 0)
		{
			result = true;
		}
		return result;
	}

	private static SPQuery GetSPQueryForPendingCreateHierarchyEntries(Guid variationItemGuid)
	{
		CamlQueryHelper camlQueryHelper = new CamlQueryHelper();
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "Status", (SPFieldType)1, 1.ToString(CultureInfo.InvariantCulture));
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "Label", (SPFieldType)14, variationItemGuid.ToString());
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.And);
		camlQueryHelper.AddOrderByClause(CamlHelper.BuiltInOrderBy.NVPField);
		SPQuery query = camlQueryHelper.Query;
		query.RowLimit = 1u;
		ULS.SendTraceTag(1431428u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "GetSPQueryForPendingCreateHierarchyEntries: Query for Pending Create Hierarchies is : '{0}'", query.Query);
		return query;
	}

	private static SPRecycleBinQuery GetSPRecycleBinQuery()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPRecycleBinQuery val = new SPRecycleBinQuery();
		val.OrderBy = (SPRecycleBinOrderBy)1;
		val.IsAscending = true;
		val.ItemState = (SPRecycleBinItemState)1;
		return val;
	}

	internal static SPListItemCollection GetRelationshipListEntriesWithGroupId(SPList relationshipList, Guid groupId)
	{
		return GetRelationshipListEntriesWithGroupId(relationshipList, groupId.ToString());
	}

	internal static SPListItemCollection GetRelationshipListEntriesWithGroupId(SPList relationshipList, string groupId)
	{
		CommonUtilities.ConfirmNotNull(relationshipList, "RelationshipList");
		SPQuery sPQueryOnGroupId = GetSPQueryOnGroupId(groupId);
		return relationshipList.GetItems(sPQueryOnGroupId);
	}

	internal static SPListItem GetRelationshipListEntryWithGroupIdAndObjectUrl(SPList relationshipList, string groupId, string objectUrl)
	{
		CommonUtilities.ConfirmNotNull(relationshipList, "RelationshipList");
		SPListItem result = null;
		checked
		{
			if (groupId != null && objectUrl != null)
			{
				SPQuery sPQueryOnGroupId = GetSPQueryOnGroupId(groupId);
				SPListItemCollection items = relationshipList.GetItems(sPQueryOnGroupId);
				bool flag = false;
				objectUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(objectUrl);
				for (int num = ((SPBaseCollection)items).Count - 1; num >= 0; num--)
				{
					string objectUrlInServerRelativeForm = GetObjectUrlInServerRelativeForm(items[num]);
					objectUrlInServerRelativeForm = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(objectUrlInServerRelativeForm);
					if (objectUrlInServerRelativeForm.Equals(objectUrl, StringComparison.OrdinalIgnoreCase))
					{
						if (!flag)
						{
							result = items[num];
							flag = true;
						}
						else
						{
							((SPItem)items[num]).Delete();
						}
					}
				}
			}
			return result;
		}
	}

	internal static SPListItem GetRelationshipListEntryWithGroupIdAndVariationLabel(SPList relationshipList, string groupId, VariationLabel label)
	{
		CommonUtilities.ConfirmNotNull(relationshipList, "RelationshipList");
		SPListItem result = null;
		if (groupId != null && label != null)
		{
			SPQuery sPQueryOnGroupId = GetSPQueryOnGroupId(groupId);
			SPListItemCollection items = relationshipList.GetItems(sPQueryOnGroupId);
			string siteRelativeUrlFromFullUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(label.TopWebUrl);
			siteRelativeUrlFromFullUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl);
			for (int i = 0; i < ((SPBaseCollection)items).Count; i = checked(i + 1))
			{
				string objectUrlInServerRelativeForm = GetObjectUrlInServerRelativeForm(items[i]);
				objectUrlInServerRelativeForm = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(objectUrlInServerRelativeForm);
				if (objectUrlInServerRelativeForm.StartsWith(siteRelativeUrlFromFullUrl, StringComparison.OrdinalIgnoreCase))
				{
					result = items[i];
					break;
				}
			}
		}
		return result;
	}

	internal static SPListItem GetRelationshipListEntryOfVariationRootWeb(SPList relationshipList)
	{
		CommonUtilities.ConfirmNotNull(relationshipList, "RelationshipList");
		SPQuery sPQueryOnGroupId = GetSPQueryOnGroupId("F68A02C8-2DCC-4894-B67D-BBAED5A066F9");
		SPListItemCollection items = relationshipList.GetItems(sPQueryOnGroupId);
		return RemoveAllExceptOneSPListItem(items);
	}

	internal static void SetRelationshipListEntryOfVariationRootWeb(SPList relationshipList, string variationRootWebUrl)
	{
		CommonUtilities.ConfirmNotNull(relationshipList, "RelationshipList");
		CommonUtilities.ConfirmNotNull(variationRootWebUrl, "VariationRootWebUrl");
		SPListItem val = GetRelationshipListEntryOfVariationRootWeb(relationshipList);
		if (val == null)
		{
			val = relationshipList.AddItem();
			((SPItem)val)["GroupGuid"] = VariationRootWebGroupGuid;
		}
		((SPItem)val)["Deleted"] = false;
		((SPItem)val)["ObjectID"] = variationRootWebUrl;
		((SPItem)val)["ParentAreaID"] = string.Empty;
		((SPItem)val).Update();
	}

	internal static void SetRelationshipListEntryDeletedStatus(SPList relationshipList, string groupId, string pageUrl, bool deleted)
	{
		SPListItem relationshipListEntryWithGroupIdAndObjectUrl = GetRelationshipListEntryWithGroupIdAndObjectUrl(relationshipList, groupId, pageUrl);
		if (relationshipListEntryWithGroupIdAndObjectUrl != null)
		{
			((SPItem)relationshipListEntryWithGroupIdAndObjectUrl)["Deleted"] = deleted;
			((SPItem)relationshipListEntryWithGroupIdAndObjectUrl).Update();
		}
	}

	internal static void SetRelationshipListEntryDeletedStatusAndLastPropagatedSourcePageVersion(SPList relationshipList, string groupId, string pageUrl, bool deleted, string sourcePageVersion)
	{
		SPListItem relationshipListEntryWithGroupIdAndObjectUrl = GetRelationshipListEntryWithGroupIdAndObjectUrl(relationshipList, groupId, pageUrl);
		if (relationshipListEntryWithGroupIdAndObjectUrl != null)
		{
			((SPItem)relationshipListEntryWithGroupIdAndObjectUrl)["Deleted"] = deleted;
			((SPItem)relationshipListEntryWithGroupIdAndObjectUrl)["LastPropagatedSourcePageVersion"] = sourcePageVersion;
			((SPItem)relationshipListEntryWithGroupIdAndObjectUrl).Update();
		}
	}

	internal static string GetRelationshipListEntryLastPropagatedSourcePageVersion(SPList relationshipList, string groupId, string pageUrl)
	{
		SPListItem relationshipListEntryWithGroupIdAndObjectUrl = GetRelationshipListEntryWithGroupIdAndObjectUrl(relationshipList, groupId, pageUrl);
		if (relationshipListEntryWithGroupIdAndObjectUrl != null)
		{
			return GetLastPropagatedSourcePageVersionProperty(relationshipListEntryWithGroupIdAndObjectUrl);
		}
		return string.Empty;
	}

	internal static string GetGroupGuidProperty(SPListItem item)
	{
		return CommonUtilities.GetStringProperty((SPItem)(object)item, "GroupGuid");
	}

	internal static string GetObjectUrlProperty(SPListItem item)
	{
		return CommonUtilities.GetUrlProperty((SPItem)(object)item, "ObjectID");
	}

	internal static string GetObjectUrlInServerRelativeForm(SPListItem item)
	{
		string objectUrlProperty = GetObjectUrlProperty(item);
		return CommonUtilities.GetSiteRelativeUrlFromFullUrl(objectUrlProperty);
	}

	internal static bool GetDeletedProperty(SPListItem item)
	{
		return CommonUtilities.GetBoolProperty(((SPItem)item)["Deleted"], defaultVal: false);
	}

	internal static string GetLastPropagatedSourcePageVersionProperty(SPListItem item)
	{
		return CommonUtilities.GetStringProperty((SPItem)(object)item, "LastPropagatedSourcePageVersion");
	}

	internal static void RemoveRelationshipListEntriesOfPublishingWebAndItsPublishingPages(SPList relationshipList, PublishingWeb area)
	{
		RemoveRelationshipListEntryOfPublishingWeb(relationshipList, area);
		area.IterateOverAllPages(delegate(PublishingPage page)
		{
			RemoveRelationshipListEntryOfPublishingPage(relationshipList, page);
		});
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessLists(area.Web.Lists, delegate(SPList list)
		{
			if (MultiLingualResourceList.IsMultiLingualResource(list))
			{
				MultiLingualResourceList multiLingualResourceList = new MultiLingualResourceList(list);
				RemoveRelationshipListEntry(relationshipList, multiLingualResourceList.VariationGroupId.ToString(), list.RootFolder.ServerRelativeUrl);
			}
		}, delegate(SPList list, Exception e)
		{
			ULS.SendTraceTag(1445952u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "RemoveRelationshipListEntriesOfPublishingWebAndItsPublishingPages failed to process list {0} : {1}", list.Title, e.Message);
			return false;
		});
	}

	internal static void RemoveRelationshipListEntryOfPublishingWeb(SPList relationshipList, PublishingWeb area)
	{
		CommonUtilities.ConfirmNotNull(area, "Area");
		string variationGroupId = area.VariationGroupId;
		string serverRelativeUrl = area.Web.ServerRelativeUrl;
		RemoveRelationshipListEntry(relationshipList, variationGroupId, serverRelativeUrl);
	}

	internal static void RemoveRelationshipListEntryOfPublishingPage(SPList relationshipList, PublishingPage page)
	{
		CommonUtilities.ConfirmNotNull(page, "Page");
		string variationGroupId = page.VariationGroupId;
		string objectUrl = CommonUtilities.ConcatUrls(page.ListItem.Web.ServerRelativeUrl, page.Url);
		RemoveRelationshipListEntry(relationshipList, variationGroupId, objectUrl);
	}

	internal static void RemoveRelationshipListEntry(SPList relationshipList, string groupId, string objectUrl)
	{
		CommonUtilities.ConfirmNotNull(relationshipList, "RelationshipList");
		if (groupId == null || objectUrl == null)
		{
			return;
		}
		SPQuery sPQueryOnGroupId = GetSPQueryOnGroupId(groupId);
		SPListItemCollection items = relationshipList.GetItems(sPQueryOnGroupId);
		objectUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(objectUrl);
		checked
		{
			for (int num = ((SPBaseCollection)items).Count - 1; num >= 0; num--)
			{
				string objectUrlInServerRelativeForm = GetObjectUrlInServerRelativeForm(items[num]);
				objectUrlInServerRelativeForm = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(objectUrlInServerRelativeForm);
				if (objectUrlInServerRelativeForm.Equals(objectUrl, StringComparison.OrdinalIgnoreCase))
				{
					((SPItem)items[num]).Delete();
				}
			}
		}
	}

	internal static void RemoveRelationshipListEntry(SPList relationshipList, string groupId)
	{
		CommonUtilities.ConfirmNotNull(relationshipList, "RelationshipList");
		if (groupId != null)
		{
			SPQuery sPQueryOnGroupId = GetSPQueryOnGroupId(groupId);
			SPListItemCollection items = relationshipList.GetItems(sPQueryOnGroupId);
			RemoveSPListItemCollection(items);
		}
	}

	internal static void RecycleRelationshipListEntry(SPList relationshipList, string groupId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(relationshipList, "RelationshipList");
		if (groupId == null)
		{
			return;
		}
		SPQuery sPQueryOnGroupId = GetSPQueryOnGroupId(groupId);
		SPListItemCollection items = relationshipList.GetItems(sPQueryOnGroupId);
		foreach (SPListItem item in (SPBaseCollection)items)
		{
			SPListItem val = item;
			CommonUtilities.SetTextFieldValue(val, FieldId.Title, groupId);
			((SPItem)val).Update();
		}
		items = relationshipList.GetItems(sPQueryOnGroupId);
		RecycleSPListItemCollection(items);
	}

	internal static void DeleteAllEntriesForLabel(SPList relationshipList, Guid labelId)
	{
		SPQuery sPQueryOnLabelId = GetSPQueryOnLabelId(labelId);
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(relationshipList, sPQueryOnLabelId, fIterateInReverseOrder: true, delegate(SPListItem item)
		{
			((SPItem)item).Delete();
		}, null);
	}

	internal static void RestoreRelationshipListEntry(SPWeb rootWeb, SPList relationshipList, string groupId)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(rootWeb, "RootWeb");
		CommonUtilities.ConfirmNotNull(relationshipList, "RelationshipList");
		if (groupId == null)
		{
			return;
		}
		SPRecycleBinItemCollection val = null;
		SPRecycleBinQuery sPRecycleBinQuery = GetSPRecycleBinQuery();
		val = rootWeb.GetRecycleBinItems(sPRecycleBinQuery);
		string beforeUrl = CommonUtilities.ConcatUrls(rootWeb.ServerRelativeUrl, "Relationships List");
		beforeUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(beforeUrl);
		foreach (SPRecycleBinItem item in (SPBaseCollection)val)
		{
			SPRecycleBinItem val2 = item;
			string strA = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(val2.DirName);
			if (string.Compare(strA, beforeUrl, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(val2.Title, groupId, StringComparison.OrdinalIgnoreCase) == 0)
			{
				val2.Restore();
			}
		}
		SPQuery sPQueryOnGroupId = GetSPQueryOnGroupId(groupId);
		SPListItemCollection items = relationshipList.GetItems(sPQueryOnGroupId);
		foreach (SPListItem item2 in (SPBaseCollection)items)
		{
			SPListItem val3 = item2;
			CommonUtilities.SetTextFieldValue(val3, FieldId.Title, string.Empty);
			((SPItem)val3).Update();
		}
	}

	internal static void RecycleSPListItemCollection(SPListItemCollection items)
	{
		checked
		{
			if (items != null)
			{
				for (int num = ((SPBaseCollection)items).Count - 1; num >= 0; num--)
				{
					items[num].Recycle();
				}
			}
		}
	}

	internal static void RemoveSPListItemCollection(SPListItemCollection items)
	{
		checked
		{
			if (items != null)
			{
				for (int num = ((SPBaseCollection)items).Count - 1; num >= 0; num--)
				{
					((SPItem)items[num]).Delete();
				}
			}
		}
	}

	private static SPListItem RemoveAllExceptOneSPListItem(SPListItemCollection items)
	{
		SPListItem result = null;
		checked
		{
			if (items != null && ((SPBaseCollection)items).Count > 0)
			{
				result = items[0];
				for (int num = ((SPBaseCollection)items).Count - 1; num > 0; num--)
				{
					((SPItem)items[num]).Delete();
				}
			}
			return result;
		}
	}
}
