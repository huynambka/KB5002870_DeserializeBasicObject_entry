using System;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal class VariationsCleanup
{
	private VariationsCleanup()
	{
	}

	internal static void HandleWebMovedIntoSource(PublishingWeb pubWeb)
	{
		MarkWebAsInSourceHierarchyRecursive(pubWeb);
	}

	internal static void HandleWebMovedOut(PublishingWeb pubWeb, SPList relationshipList, bool isOutOfSourceHierarchy)
	{
		RemoveVariationArtifactsForWeb(pubWeb, recurse: true, relationshipList, cleanWebProperties: true, isOutOfSourceHierarchy);
	}

	internal static void HandleLabelDeleted(VariationLabel label, PublishingWeb labelTopWeb, SPList relationshipList)
	{
		RemoveVariationArtifactsForWeb(labelTopWeb, recurse: true, relationshipList, cleanWebProperties: true, label.IsSource);
	}

	private static void MarkWebAsInSourceHierarchyRecursive(PublishingWeb pubWeb)
	{
		MarkWebAsInSourceHierarchy(pubWeb);
		PublishingWebCollection publishingWebs = pubWeb.GetPublishingWebs();
		foreach (PublishingWeb item in publishingWebs)
		{
			try
			{
				MarkWebAsInSourceHierarchy(item);
			}
			finally
			{
				item?.Close();
			}
		}
	}

	private static void MarkWebAsInSourceHierarchy(PublishingWeb pubWeb)
	{
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(pubWeb.Web, delegate
		{
			pubWeb.IsMarkedAsInVariationSourceHierarchy = true;
			pubWeb.Update();
		});
	}

	internal static void RemoveVariationArtifactsForWeb(PublishingWeb pubWeb, bool recurse, SPList relationshipList, bool cleanWebProperties, bool cleanIsSourceHierarchy)
	{
		if (relationshipList != null)
		{
			RelationshipListUtility.RemoveRelationshipListEntriesOfPublishingWebAndItsPublishingPages(relationshipList, pubWeb);
		}
		if (cleanWebProperties)
		{
			RemovePropertiesForWeb(pubWeb, cleanIsSourceHierarchy);
		}
		if (!recurse)
		{
			return;
		}
		PublishingWebCollection publishingWebs = pubWeb.GetPublishingWebs();
		foreach (PublishingWeb item in publishingWebs)
		{
			try
			{
				RemoveVariationArtifactsForWeb(item, recurse: true, relationshipList, cleanWebProperties, cleanIsSourceHierarchy);
			}
			finally
			{
				item?.Close();
			}
		}
	}

	internal static void HandleWebDeleting(SPList relationshipList, PublishingWeb pubWeb)
	{
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(relationshipList.ParentWeb, delegate
		{
			RemoveVariationArtifactsForWeb(pubWeb, recurse: true, relationshipList, cleanWebProperties: false, cleanIsSourceHierarchy: false);
		});
	}

	internal static void RemovePropertiesForWeb(PublishingWeb pubWeb, bool cleanIsSourceHierarchy)
	{
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(pubWeb.Web, delegate
		{
			pubWeb.VariationGroupId = string.Empty;
			if (cleanIsSourceHierarchy)
			{
				pubWeb.IsMarkedAsInVariationSourceHierarchy = false;
			}
			pubWeb.Update();
			try
			{
				pubWeb.IterateOverAllPages(delegate(PublishingPage page)
				{
					RemovePropertiesForPage(page);
				});
			}
			catch (InvalidPublishingWebException)
			{
			}
		});
	}

	internal static void RemovePropertiesForPage(PublishingPage page)
	{
		page.ListItem[FieldId.VariationRelationshipLink] = string.Empty;
		page.VariationGroupId = string.Empty;
		page.ListItem.SystemUpdate();
	}

	internal static void RecycleRelationshipListItemAndBuddyItems(CachedVariationSettings variationSettings, SPWeb rootWeb, SPList relationshipList, string groupId, string pageUrl)
	{
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, delegate
		{
			VariationLabel sourceLabel = variationSettings.SourceLabel;
			SPListItem relationshipListEntryWithGroupIdAndVariationLabel = RelationshipListUtility.GetRelationshipListEntryWithGroupIdAndVariationLabel(relationshipList, groupId, sourceLabel);
			bool flag = false;
			bool flag2 = false;
			if (relationshipListEntryWithGroupIdAndVariationLabel != null)
			{
				flag = true;
				string objectUrlInServerRelativeForm = RelationshipListUtility.GetObjectUrlInServerRelativeForm(relationshipListEntryWithGroupIdAndVariationLabel);
				flag2 = string.Compare(CommonUtilities.EnsureUrlStartsAndEndsWithSlash(objectUrlInServerRelativeForm), CommonUtilities.EnsureUrlStartsAndEndsWithSlash(pageUrl), StringComparison.OrdinalIgnoreCase) == 0;
			}
			if (!flag || flag2)
			{
				RelationshipListUtility.RecycleRelationshipListEntry(relationshipList, groupId);
			}
		});
	}

	internal static void RestoreRelationshipListItemAndBuddyItems(SPWeb rootWeb, SPList relationshipList, string groupId)
	{
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, delegate
		{
			RelationshipListUtility.RestoreRelationshipListEntry(rootWeb, relationshipList, groupId);
		});
	}

	internal static void UpdateRelationshipListItemDeletedStatus(CachedVariationSettings variationSettings, SPWeb rootWeb, SPList relationshipList, string groupId, string pageUrl, bool deleted)
	{
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, checked(delegate
		{
			SPListItem relationshipListEntryWithGroupIdAndObjectUrl = RelationshipListUtility.GetRelationshipListEntryWithGroupIdAndObjectUrl(relationshipList, groupId, pageUrl);
			if (relationshipListEntryWithGroupIdAndObjectUrl != null)
			{
				((SPItem)relationshipListEntryWithGroupIdAndObjectUrl)["Deleted"] = deleted;
				((SPItem)relationshipListEntryWithGroupIdAndObjectUrl).Update();
			}
			else if (deleted)
			{
				SPListItemCollection relationshipListEntriesWithGroupId = RelationshipListUtility.GetRelationshipListEntriesWithGroupId(relationshipList, groupId);
				string rootPublishingWebUrl = variationSettings.RootPublishingWebUrl;
				if (relationshipListEntriesWithGroupId != null && !string.IsNullOrEmpty(rootPublishingWebUrl))
				{
					rootPublishingWebUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(rootPublishingWebUrl);
					rootPublishingWebUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(rootPublishingWebUrl);
					for (int num = ((SPBaseCollection)relationshipListEntriesWithGroupId).Count - 1; num >= 0; num--)
					{
						string objectUrlInServerRelativeForm = RelationshipListUtility.GetObjectUrlInServerRelativeForm(relationshipListEntriesWithGroupId[num]);
						objectUrlInServerRelativeForm = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(objectUrlInServerRelativeForm);
						if (!objectUrlInServerRelativeForm.StartsWith(rootPublishingWebUrl, StringComparison.OrdinalIgnoreCase))
						{
							((SPItem)relationshipListEntriesWithGroupId[num]).Delete();
						}
					}
				}
			}
		}));
	}
}
