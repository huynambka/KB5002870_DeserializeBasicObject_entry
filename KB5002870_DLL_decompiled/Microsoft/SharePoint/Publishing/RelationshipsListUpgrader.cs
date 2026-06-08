using System;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Publishing;

internal class RelationshipsListUpgrader
{
	private SPLog log;

	internal RelationshipsListUpgrader(SPLog log)
	{
		CommonUtilities.ConfirmNotNull(log, "log");
		this.log = log;
	}

	internal void UpgradeRelationshipListV4(SPWeb rootWeb)
	{
		CommonUtilities.ConfirmNotNull(rootWeb, "rootWeb");
		SPList relationshipList = RelationshipListUtility.GetRelationshipList(rootWeb);
		if (relationshipList != null && RootProvisioner.EnsureV5VariationsFields(relationshipList.Fields))
		{
			SPField val = relationshipList.Fields["Status"];
			if (val != null)
			{
				val.ShowInEditForm = false;
				val.Update();
			}
			log.Info(string.Format(CultureInfo.InvariantCulture, "Relationships list fields updated for {0}", new object[1] { rootWeb.ServerRelativeUrl }));
			relationshipList.Update();
		}
	}

	internal void UpgradeEntriesWithGroupId(SPSite site, PublishingWeb parentWeb, VariationSettings varSettings)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(site, "site");
		CommonUtilities.ConfirmNotNull(parentWeb, "parentWeb");
		CommonUtilities.ConfirmNotNull(varSettings, "varSettings");
		if (string.IsNullOrEmpty(parentWeb.VariationGroupId))
		{
			log.Info(string.Format(CultureInfo.InvariantCulture, "{0} is in variation source hierarchy but is not a variation source", new object[1] { parentWeb.Url }));
			return;
		}
		if (!Guid.TryParse(parentWeb.VariationGroupId, out var result))
		{
			log.Warning(string.Format(CultureInfo.InvariantCulture, "Site {0} did not have a valid group id", new object[1] { parentWeb.Url }));
			return;
		}
		log.Info(string.Format(CultureInfo.InvariantCulture, "Upgrading site {0} and entries with group id {1}", new object[2] { parentWeb.Url, parentWeb.VariationGroupId }));
		SPListItemCollection relationshipListEntriesWithGroupId = RelationshipListUtility.GetRelationshipListEntriesWithGroupId(RelationshipListUtility.GetRelationshipList(site.RootWeb), result);
		ReadOnlyCollection<VariationLabel> labels = varSettings.Labels;
		foreach (SPListItem item in (SPBaseCollection)relationshipListEntriesWithGroupId)
		{
			SPListItem relationshipItem = item;
			VariationLabel parentLabelForEntry = GetParentLabelForEntry(relationshipItem, labels);
			if (parentLabelForEntry != null)
			{
				UpgradeRelationshipEntry(relationshipItem, parentLabelForEntry, RelationshipType.SPWeb);
			}
		}
	}

	internal void UpgradeRelationshipEntry(SPListItem relationshipItem, VariationLabel label, RelationshipType objType)
	{
		//IL_0077: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(relationshipItem, "relationshipItem");
		((SPItem)relationshipItem)["EntryType"] = (int)objType;
		((SPItem)relationshipItem)["Status"] = 3;
		((SPItem)relationshipItem)["Label"] = label.ItemUniqueId;
		try
		{
			((SPItem)relationshipItem).Update();
			log.Info(string.Format(CultureInfo.InvariantCulture, "Relationship Item was updated successfully for label {0}", new object[1] { label.Title }));
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			log.WriteLog(string.Format(CultureInfo.InvariantCulture, "Updating relationship entry for label {0} failed", new object[1] { label.Title }), (Exception)(object)ex2, (LogLevel)2);
		}
	}

	private VariationLabel GetParentLabelForEntry(SPListItem relationshipItem, ReadOnlyCollection<VariationLabel> labels)
	{
		VariationLabel variationLabel = null;
		CommonUtilities.ConfirmNotNull(relationshipItem, "relationshipItem");
		if (labels == null || labels.Count <= 0)
		{
			return variationLabel;
		}
		string objectUrlProperty = RelationshipListUtility.GetObjectUrlProperty(relationshipItem);
		if (string.IsNullOrEmpty(objectUrlProperty))
		{
			log.Warning("Invalid entry in relationships list with no url");
			return variationLabel;
		}
		foreach (VariationLabel label in labels)
		{
			string value = CommonUtilities.EnsureEndsWithPathSeparator(label.TopWebUrl);
			if (objectUrlProperty.StartsWith(value, StringComparison.OrdinalIgnoreCase) || string.Compare(objectUrlProperty, label.TopWebUrl, StringComparison.OrdinalIgnoreCase) == 0)
			{
				variationLabel = label;
				log.Info(string.Format(CultureInfo.InvariantCulture, "Variation found for label {0}: {1}", new object[2] { label.Title, objectUrlProperty }));
				break;
			}
		}
		if (variationLabel == null)
		{
			log.Warning(string.Format(CultureInfo.InvariantCulture, "An entry with url {0} in the relationships list does not belong to any variation", new object[1] { objectUrlProperty }));
		}
		return variationLabel;
	}

	internal static void EnsureFieldsIndexed(SPWeb rootWeb)
	{
		CommonUtilities.ConfirmNotNull(rootWeb, "rootWeb");
		SPList relationshipList = RelationshipListUtility.GetRelationshipList(rootWeb);
		if (relationshipList == null)
		{
			ULS.SendTraceTag(74019u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "RelationshipsList was not found for web {0}", rootWeb.ServerRelativeUrl);
		}
		string[] array = new string[2] { "Status", "Label" };
		string[] array2 = array;
		foreach (string text in array2)
		{
			SPField field = relationshipList.Fields[text];
			bool? flag = ContentIterator.EnsureFieldIndexedEx(relationshipList, field, deferIndexCreation: false);
			if (flag.HasValue && !flag.Value)
			{
				ULS.SendTraceTag(74048u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "field {0} could not be indexed for RelationshipsList in web {1}", text, rootWeb.ServerRelativeUrl);
			}
		}
	}
}
