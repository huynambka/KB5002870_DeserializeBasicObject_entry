using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class PagesListCPVEventReceiver : SPItemEventReceiver
{
	internal static readonly int MaxMinorVersion = 512;

	public override void ItemCheckedIn(SPItemEventProperties eventProperties)
	{
		CommonUtilities.ConfirmNotNull(eventProperties, "eventProperties");
		_ = eventProperties.ListId;
		if (SpawnSitesJobDefinition.BulkOperationContext.ContainsKey(eventProperties.ListId))
		{
			ULS.SendTraceTag(295700u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ItemCheckedin event receiver skipping for list {0} in site {1} because a create list bulk operation is in progress for this list since {2}.", eventProperties.ListId.ToString(), eventProperties.WebUrl, ((DateTime)SpawnSitesJobDefinition.BulkOperationContext[eventProperties.ListId]).ToLocalTime());
			return;
		}
		SPListItem val = null;
		PublishingPage publishingPage = null;
		val = eventProperties.ListItem;
		publishingPage = InitializeEventPage(val);
		if (publishingPage != null)
		{
			if (!val.ParentList.EnableMinorVersions && !val.ParentList.EnableModeration && publishingPage.IsInVariationSourceHierarchy)
			{
				EnqueueWorkItemPropagateVariationSourcePage(eventProperties, val);
			}
			else if (!string.IsNullOrEmpty(publishingPage.VariationGroupId))
			{
				UpdateVariationVersionIfRequired(val, publishingPage);
			}
		}
	}

	private static void UpdateVariationVersionIfRequired(SPListItem currentItem, PublishingPage currentPage)
	{
		SPFolder rootFolder = currentItem.ParentList.RootFolder;
		Hashtable properties = rootFolder.Properties;
		if (!properties.ContainsKey("VariationNotificationCheckedoutPagedIds"))
		{
			ULS.SendTraceTag(129172u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "There were no updates required for page {0} on checkin", currentPage.Url);
			return;
		}
		string text = properties["VariationNotificationCheckedoutPagedIds"] as string;
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(129173u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "There were no updates required for page {0} on checkin because the property bag had no values for VariationNotificationCheckedoutPagedIdsKey ", currentPage.Url);
			return;
		}
		string[] array = text.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string[] array3 = text2.Split(":".ToCharArray(), StringSplitOptions.None);
			if (array3.Length < 2 || array3.Length > 3)
			{
				ULS.SendTraceTag(129174u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "Invalid value {0} in checked out page ids in property bag in parent list of {1}", array3, currentPage.Url);
			}
			int num = int.Parse(array3[0]);
			if (((SPItem)currentItem).ID != num)
			{
				continue;
			}
			ULS.SendTraceTag(129175u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "{0} was found in the list property bag via entry {1}. This means current version could not be updated by the timer job because this page was checked out.", currentPage.Url, array3);
			if (currentPage.CurrentSourcePageVersion != array3[1])
			{
				ULS.SendTraceTag(129176u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Current version for {0} will be updated to {1}", currentPage.Url, array3[1]);
				currentPage.CurrentSourcePageVersion = array3[1];
				string empty = string.Empty;
				if (array3.Length == 3)
				{
					empty = array3[2];
					if (currentPage.ReconciledSourcePageVersion == empty)
					{
						currentPage.ReconciledSourcePageVersion = array3[1];
						ULS.SendTraceTag(1106904u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "ReconciledSourcePageVersion for {0} will be updated to {1} as well because the old reconciled source version was published", currentPage.Url, array3[1]);
					}
				}
				currentPage.ListItem.SystemUpdate(false);
			}
			else
			{
				ULS.SendTraceTag(129177u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Current version for {0} was already up-to-date with {1}. Entry will be removed from the list property bag", currentPage.Url, array3[1]);
			}
			text = PublishingPage.CheckForExistingIdAndRemove(text, text2);
			if (string.IsNullOrEmpty(text))
			{
				properties.Remove("VariationNotificationCheckedoutPagedIds");
			}
			else
			{
				properties["VariationNotificationCheckedoutPagedIds"] = text;
			}
			rootFolder.Update();
			break;
		}
	}

	public override void ItemUpdated(SPItemEventProperties eventProperties)
	{
		CommonUtilities.ConfirmNotNull(eventProperties, "eventProperties");
		try
		{
			FriendlyUrlEventReceiver.ItemUpdated(eventProperties);
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(2474131u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "FriendlyUrlEventReceiver: Unable to perform ItemUpdated fixup because user does not have Taxonomy permissions");
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(1975938u, ULSCat.msoulscat_CMS_Publishing, ex2);
		}
		SPListItem val = null;
		PublishingPage publishingPage = null;
		if (!IsApproveOrScheduled(eventProperties))
		{
			return;
		}
		val = eventProperties.ListItem;
		publishingPage = InitializeEventPage(val);
		if (publishingPage != null)
		{
			string promotedMinorVersion = GetPromotedMinorVersion(eventProperties);
			if (publishingPage.IsInVariationSourceHierarchy)
			{
				EnqueueWorkItemPropagateVariationSourcePage(eventProperties, publishingPage.ListItem, promotedMinorVersion);
			}
		}
	}

	private static void EnqueueWorkItemPropagateVariationSourcePage(SPItemEventProperties eventProperties, SPListItem currentItem)
	{
		EnqueueWorkItemPropagateVariationSourcePage(eventProperties, currentItem, string.Empty);
	}

	private static void EnqueueWorkItemPropagateVariationSourcePage(SPItemEventProperties eventProperties, SPListItem currentItem, string promotedMinorVersion)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		string webUrl = eventProperties.WebUrl;
		int itemID = ((SPItem)currentItem).ID;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(webUrl);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					ULS.SendTraceTag(943289715u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "Enqueuing Propagate Variation Page Workitem.");
					VariationWorkItemHelper.EnqueuePropagatePageWorkItem(val, val2, itemID, VariationJobType.SyncPagesEventReceiver, DateTime.UtcNow, null, promotedMinorVersion);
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

	public override void ItemAdded(SPItemEventProperties eventProperties)
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(eventProperties, "eventProperties");
		try
		{
			FriendlyUrlEventReceiver.ItemAdded(eventProperties);
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(2474132u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "FriendlyUrlEventReceiver: Unable to perform ItemAdded fixup because user does not have Taxonomy permissions");
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(1975939u, ULSCat.msoulscat_CMS_Publishing, ex2);
		}
		_ = eventProperties.ListId;
		if (SpawnSitesJobDefinition.BulkOperationContext.ContainsKey(eventProperties.ListId))
		{
			ULS.SendTraceTag(295701u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ItemAdded event receiver skipping for list {0} in site {1} because a create list bulk operation is in progress for this list.", eventProperties.ListId.ToString(), eventProperties.WebUrl);
			return;
		}
		SPListItem val = null;
		PublishingPage publishingPage = null;
		val = eventProperties.ListItem;
		publishingPage = InitializeEventPage(val);
		if (publishingPage == null || string.IsNullOrEmpty(publishingPage.VariationGroupId))
		{
			return;
		}
		string groupId = publishingPage.VariationGroupId;
		Guid siteID = ((SPEventPropertiesBase)eventProperties).SiteId;
		CachedVariationSettings cvs = CachedVariationSettings.CreateVariationSettings(((SPEventPropertiesBase)eventProperties).SiteId, eventProperties.Zone);
		string pageUrl = CommonUtilities.ConcatUrls(val.Web.ServerRelativeUrl, publishingPage.Url);
		string pageUrl2 = CommonUtilities.ConvertToAbsoluteUrl(pageUrl, cvs.SiteUrl);
		bool isInNonSourceVariationHierarchy = false;
		bool isInSourceVariationHierarchy = false;
		EvaluateEventPageLocation(cvs, pageUrl2, ref isInSourceVariationHierarchy, ref isInNonSourceVariationHierarchy);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected O, but got Unknown
			SPSite val2 = new SPSite(siteID, eventProperties.Zone);
			try
			{
				SPWeb rootWeb = val2.RootWeb;
				try
				{
					SPList relationshipList = RelationshipListUtility.GetRelationshipList(rootWeb);
					if (isInNonSourceVariationHierarchy)
					{
						VariationsCleanup.UpdateRelationshipListItemDeletedStatus(cvs, rootWeb, relationshipList, groupId, pageUrl, deleted: false);
					}
					else if (isInSourceVariationHierarchy)
					{
						VariationsCleanup.RestoreRelationshipListItemAndBuddyItems(rootWeb, relationshipList, groupId);
					}
				}
				finally
				{
					((IDisposable)rootWeb)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		});
	}

	public override void ItemDeleting(SPItemEventProperties eventProperties)
	{
		CommonUtilities.ConfirmNotNull(eventProperties, "eventProperties");
		SPListItem val = null;
		PublishingPage publishingPage = null;
		val = eventProperties.ListItem;
		publishingPage = InitializeEventPage(val);
		if (publishingPage != null && !string.IsNullOrEmpty(publishingPage.VariationGroupId))
		{
			string key = CommonUtilities.ConcatUrls(val.Web.ServerRelativeUrl, publishingPage.Url);
			HttpRuntime.Cache[key] = publishingPage.VariationGroupId;
		}
	}

	public override void ItemDeleted(SPItemEventProperties eventProperties)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(eventProperties, "eventProperties");
		try
		{
			FriendlyUrlEventReceiver.ItemDeleted(eventProperties);
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(2474133u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "FriendlyUrlEventReceiver: Unable to perform ItemDeleted fixup because user does not have Taxonomy permissions");
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(1975940u, ULSCat.msoulscat_CMS_Publishing, ex2);
		}
		string pageUrl = CommonUtilities.EnsureUrlStartsWithSlash(CommonUtilities.ConcatUrls(eventProperties.RelativeWebUrl, eventProperties.BeforeUrl));
		string groupId = HttpRuntime.Cache[pageUrl] as string;
		if (string.IsNullOrEmpty(groupId))
		{
			return;
		}
		Guid siteID = ((SPEventPropertiesBase)eventProperties).SiteId;
		CachedVariationSettings cvs = CachedVariationSettings.CreateVariationSettings(((SPEventPropertiesBase)eventProperties).SiteId, eventProperties.Zone);
		string pageUrl2 = CommonUtilities.ConvertToAbsoluteUrl(pageUrl, cvs.SiteUrl);
		bool isInNonSourceVariationHierarchy = false;
		bool isInSourceVariationHierarchy = false;
		EvaluateEventPageLocation(cvs, pageUrl2, ref isInSourceVariationHierarchy, ref isInNonSourceVariationHierarchy);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected O, but got Unknown
			SPSite val = new SPSite(siteID, eventProperties.Zone);
			try
			{
				SPWeb rootWeb = val.RootWeb;
				try
				{
					SPList relationshipList = RelationshipListUtility.GetRelationshipList(rootWeb);
					if (isInNonSourceVariationHierarchy)
					{
						VariationsCleanup.UpdateRelationshipListItemDeletedStatus(cvs, rootWeb, relationshipList, groupId, pageUrl, deleted: true);
					}
					else if (isInSourceVariationHierarchy)
					{
						VariationsCleanup.RecycleRelationshipListItemAndBuddyItems(cvs, rootWeb, relationshipList, groupId, pageUrl);
					}
				}
				finally
				{
					((IDisposable)rootWeb)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		HttpRuntime.Cache.Remove(pageUrl);
	}

	private static PublishingPage InitializeEventPage(SPListItem currentItem)
	{
		PublishingPage result = null;
		try
		{
			result = PublishingPage.GetPublishingPage(currentItem);
		}
		catch (NullReferenceException)
		{
		}
		catch (ArgumentException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		catch (SPException)
		{
		}
		return result;
	}

	internal static bool IsApproveOrScheduled(SPItemEventProperties eventProperties)
	{
		SPItemEventDataCollection afterProperties = eventProperties.AfterProperties;
		object obj = afterProperties["vti_doclibmodstat"];
		if (obj != null)
		{
			int num = Convert.ToInt32(obj, CultureInfo.InvariantCulture);
			if (num == 0 || 4 == num)
			{
				return true;
			}
		}
		return false;
	}

	internal static string GetMinorVersion(string fileVersion)
	{
		string[] array = fileVersion.Split('.');
		int num = 0;
		int num2 = 0;
		num = int.Parse(array[0], CultureInfo.InvariantCulture);
		if (array.Length > 1)
		{
			num2 = int.Parse(array[1], CultureInfo.InvariantCulture);
		}
		if (num < 214783648 / MaxMinorVersion && num >= 0 && num2 < MaxMinorVersion && num2 > 0)
		{
			return checked(num * MaxMinorVersion + num2).ToString(CultureInfo.InvariantCulture);
		}
		return string.Empty;
	}

	private static string GetPromotedMinorVersion(SPItemEventProperties eventProperties)
	{
		SPItemEventDataCollection beforeProperties = eventProperties.BeforeProperties;
		string text = beforeProperties["vti_sourcecontrolversion"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			text = ((text[0] != 'V' || text.Length <= 2) ? string.Empty : GetMinorVersion(text.Substring(1)));
		}
		return text ?? string.Empty;
	}

	private static void EvaluateEventPageLocation(CachedVariationSettings cachedVariationSettings, string pageUrl, ref bool isInSourceVariationHierarchy, ref bool isInNonSourceVariationHierarchy)
	{
		isInSourceVariationHierarchy = false;
		isInNonSourceVariationHierarchy = false;
		foreach (VariationLabel spawnedLabel in cachedVariationSettings.SpawnedLabels)
		{
			string topWebUrl = spawnedLabel.TopWebUrl;
			if (string.IsNullOrEmpty(topWebUrl))
			{
				continue;
			}
			pageUrl = CommonUtilities.EnsureEndsWithPathSeparator(pageUrl);
			topWebUrl = CommonUtilities.EnsureEndsWithPathSeparator(topWebUrl);
			if (pageUrl.StartsWith(topWebUrl, StringComparison.OrdinalIgnoreCase))
			{
				if (spawnedLabel.IsSource)
				{
					isInSourceVariationHierarchy = true;
					isInNonSourceVariationHierarchy = false;
				}
				else
				{
					isInSourceVariationHierarchy = false;
					isInNonSourceVariationHierarchy = true;
				}
				break;
			}
		}
	}
}
