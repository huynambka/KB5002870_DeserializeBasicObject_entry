using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal class VariationsHelper
{
	internal static string GetVariationsGroupGuid(SPWeb web)
	{
		return web.AllProperties["Variation Group Id"] as string;
	}

	internal static void SetVariationsGroupGuid(SPWeb web, string groupGuid)
	{
		web.AllProperties["Variation Group Id"] = groupGuid;
		web.Update();
	}

	internal static void SetVariationsGroupGuid(PublishingPage page, string groupGuid)
	{
		page.VariationGroupId = groupGuid;
		page.ListItem.SystemUpdate();
	}

	internal static void SetVariationsGroupGuid(MultiLingualResourceList list, string groupGuid)
	{
		Guid variationGroupId = new Guid(groupGuid);
		list.VariationGroupId = variationGroupId;
		list.Update();
	}

	internal static void AddUpdateRelationshipListItem(SPList relationshipList, SPWeb web, string groupGuid, Guid targetLabelID)
	{
		string serverRelativeUrl = web.ServerRelativeUrl;
		SPListItem relationshipListEntryWithGroupIdAndObjectUrl = RelationshipListUtility.GetRelationshipListEntryWithGroupIdAndObjectUrl(relationshipList, groupGuid, serverRelativeUrl);
		if (relationshipListEntryWithGroupIdAndObjectUrl == null)
		{
			Console.Error.WriteLine("\tAdding a new entry of web '{0}' with GroupGuid '{1}' into the Relationship List", serverRelativeUrl, groupGuid);
			Guid groupId = new Guid(groupGuid);
			RelationshipListUtility.AddRelationshipListEntry(relationshipList, groupId, serverRelativeUrl, web.ParentWeb.ServerRelativeUrl, string.Empty, RelationshipType.SPWeb, VariationCreationStatus.Completed, targetLabelID);
		}
	}

	internal static void AddUpdateRelationshipListItem(SPList relationshipList, SPWeb web, string oldGuid, string newGuid, Guid targetLabelID)
	{
		string serverRelativeUrl = web.ServerRelativeUrl;
		Console.Error.WriteLine("\tRemoving the entry of web '{0}' with GroupGuid '{1}' from the Relationship List", serverRelativeUrl, oldGuid);
		RelationshipListUtility.RemoveRelationshipListEntry(relationshipList, oldGuid, serverRelativeUrl);
		Console.Error.WriteLine("\tAdding a new entry of web '{0}' with GroupGuid '{1}' into the Relationship List", serverRelativeUrl, newGuid);
		Guid groupId = new Guid(newGuid);
		RelationshipListUtility.AddRelationshipListEntry(relationshipList, groupId, serverRelativeUrl, web.ParentWeb.ServerRelativeUrl, string.Empty, RelationshipType.SPWeb, VariationCreationStatus.Completed, targetLabelID);
	}

	internal static void AddUpdateRelationshipListItem(SPList relationshipList, string groupGuid, string listUrl, string webUrl, Guid targetLabelID)
	{
		SPListItem relationshipListEntryWithGroupIdAndObjectUrl = RelationshipListUtility.GetRelationshipListEntryWithGroupIdAndObjectUrl(relationshipList, groupGuid, listUrl);
		if (relationshipListEntryWithGroupIdAndObjectUrl == null)
		{
			Console.Error.WriteLine("\tAdding a new entry of list '{0}' with GroupGuid '{1}' into the Relationship List", listUrl, groupGuid);
			Guid groupId = new Guid(groupGuid);
			RelationshipListUtility.AddRelationshipListEntry(relationshipList, groupId, listUrl, webUrl, string.Empty, RelationshipType.SPList, VariationCreationStatus.Completed, targetLabelID);
		}
	}

	internal static void AddUpdateRelationshipListItem(SPList relationshipList, string oldGuid, string newGuid, string listUrl, string webUrl, Guid targetLabelID)
	{
		Console.Error.WriteLine("\tRemoving the entry of list '{0}' with GroupGuid '{1}' from the Relationship List", listUrl, oldGuid);
		RelationshipListUtility.RemoveRelationshipListEntry(relationshipList, oldGuid, listUrl);
		Console.Error.WriteLine("\tAdding a new entry of list '{0}' with GroupGuid '{1}' into the Relationship List", listUrl, newGuid);
		Guid groupId = new Guid(newGuid);
		RelationshipListUtility.AddRelationshipListEntry(relationshipList, groupId, listUrl, webUrl, string.Empty, RelationshipType.SPList, VariationCreationStatus.Completed, targetLabelID);
	}

	internal static void AddUpdateRelationshipListItem(SPList relationshipList, string groupGuid, string pageUrl, string webUrl)
	{
		SPListItem relationshipListEntryWithGroupIdAndObjectUrl = RelationshipListUtility.GetRelationshipListEntryWithGroupIdAndObjectUrl(relationshipList, groupGuid, pageUrl);
		if (relationshipListEntryWithGroupIdAndObjectUrl == null)
		{
			Console.Error.WriteLine("\tAdding a new entry of page '{0}' with GroupGuid '{1}' into the Relationship List", pageUrl, groupGuid);
			Guid groupId = new Guid(groupGuid);
			RelationshipListUtility.AddRelationshipListEntry(relationshipList, groupId, pageUrl, webUrl, RelationshipType.SPListItem);
		}
	}

	internal static void AddUpdateRelationshipListItem(SPList relationshipList, string oldGuid, string newGuid, string pageUrl, string webUrl)
	{
		Console.Error.WriteLine("\tRemoving the entry of page '{0}' with GroupGuid '{1}' from the Relationship List", pageUrl, oldGuid);
		RelationshipListUtility.RemoveRelationshipListEntry(relationshipList, oldGuid, pageUrl);
		Console.Error.WriteLine("\tAdding a new entry of page '{0}' with GroupGuid '{1}' into the Relationship List", pageUrl, newGuid);
		Guid groupId = new Guid(newGuid);
		RelationshipListUtility.AddRelationshipListEntry(relationshipList, groupId, pageUrl, webUrl, RelationshipType.SPListItem);
	}

	internal static string GetPeerUrlFromVariants(SPListItemCollection variants, VariationLabel label)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		string result = string.Empty;
		if (variants != null)
		{
			string siteRelativeUrlFromFullUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(label.TopWebUrl);
			siteRelativeUrlFromFullUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl);
			foreach (SPListItem item2 in (SPBaseCollection)variants)
			{
				SPListItem item = item2;
				string objectUrlInServerRelativeForm = RelationshipListUtility.GetObjectUrlInServerRelativeForm(item);
				if (CommonUtilities.EnsureUrlStartsAndEndsWithSlash(objectUrlInServerRelativeForm).StartsWith(siteRelativeUrlFromFullUrl, StringComparison.OrdinalIgnoreCase))
				{
					result = objectUrlInServerRelativeForm;
					break;
				}
			}
		}
		return result;
	}

	internal static void StartVariationsSpawnJob(SPSite site, PublishingWeb area, bool recursive, string label)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		CachedVariationSettings cachedVariationSettings = CachedVariationSettings.CreateVariationSettings(site.ID);
		if (!string.IsNullOrEmpty(label))
		{
			bool flag = false;
			foreach (VariationLabel spawnedLabel in cachedVariationSettings.SpawnedLabels)
			{
				if (label.Equals(spawnedLabel.Title, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, Resources.GetString("CmdErrorInvalidVariationLabel"), new object[2] { site.Url, label }));
			}
		}
		else
		{
			label = string.Empty;
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			SPSite val = new SPSite(site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(area.Web.ID);
				try
				{
					SPWeb parentWeb = val2.ParentWeb;
					try
					{
					}
					finally
					{
						((IDisposable)parentWeb)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}
}
