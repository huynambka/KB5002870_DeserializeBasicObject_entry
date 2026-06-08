using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class MySitePersonalSiteUpgrader : MySiteUpgraderBase
{
	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotSiteScope", new object[0]));
		}
		base.Log.InfoTag(2455070u, "Begin Do" + upgradeActionName + "() [SPWeb Url=" + val.RootWeb.Url + "]");
		switch (upgradeActionName)
		{
		case "MySite_MyTasksDashboardUpgrade":
		{
			MySitePersonalSite_MyTasksDashboardUpgrader mySitePersonalSite_MyTasksDashboardUpgrader = new MySitePersonalSite_MyTasksDashboardUpgrader();
			mySitePersonalSite_MyTasksDashboardUpgrader.MySite_MyTasksDashboardUpgrade(val);
			break;
		}
		case "MySite_ContentFollowingUpgrade":
			DoMySite_ContentFollowingUpgrade(val);
			break;
		case "MySite_MicroBlogCtrlUpgrade":
			DoMySite_MicroBlogCtrlUpgrade(val);
			break;
		case "MySite_MicroBlogListUpgrade":
			DoMySite_MicroBlogListUpgrade(val);
			break;
		case "MySite_ContentFollowingListUpgrade":
			DoMySite_ContentFollowingListUpgrade(val, migrate: false);
			break;
		case "MySite_ContentFollowingListMigrate":
			DoMySite_ContentFollowingListUpgrade(val, migrate: true);
			break;
		case "MySite_DeactivateFeaturesUpgrade":
			DoMySite_DeactivateFeaturesUpgrade(val);
			break;
		case "MySite_SearchResultsUpgrade":
			DoMySite_SearchResultsUpgrade(val);
			break;
		case "MySite_ReactivateUnifiedNavigationUpgrade":
			DoMySite_ReactivateUnifiedNavigationFeatures(val);
			break;
		case "MySite_EnableShareByLink":
			DoMySite_EnableShareByLink(val);
			break;
		case "MySite_MicroBlogListScopeUpgrade":
			DoMySite_MicroBlogListScopeUpgrade(val);
			break;
		case "MySite_LogoUpgrade":
			DoMySite_LogoUpgrade(val);
			break;
		case "MySite_DeleteOrMoveRecentNode":
			DoMySite_DeleteOrMoveRecentNode(val);
			break;
		case "MySite_PersonalDoclibPermissionReset":
			base.Log.InfoTag(4536098u, "Begin DoMySite_PersonalDocLicPermissionReset() [SPWeb Url=" + val.RootWeb.Url + "]");
			DoMySite_PersonalDocLicPermissionReset(val);
			base.Log.InfoTag(4536099u, "End DoMySite_PersonalDocLicPermissionReset() [SPWeb Url=" + val.RootWeb.Url + "]");
			break;
		case "MySite_DocumentTurnOffParserEnabledUpgrade":
			MySiteDocumentParserHelpers.MySite_DocumentTurnOffParserEnabledUpgrade(base.Log, val);
			break;
		}
		base.Log.InfoTag(2455071u, "End Do" + upgradeActionName + "() [SPWeb Url=" + val.RootWeb.Url + "]");
	}

	private void DoMySite_PersonalDocLicPermissionReset(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		try
		{
			SPList val = rootWeb.Lists.TryGetList(SPUtility.GetLocalizedString("$Resources:spscore,PersonalSiteOnet_List_PersonalDocuments;", (string)null, rootWeb.Language));
			if (val == null)
			{
				base.Log.InfoTag(4536128u, "Personal doc lib doesn't exist. Potentially deleted by users at web " + rootWeb.Url);
				return;
			}
			if (!((SPSecurableObject)val).HasUniqueRoleAssignments)
			{
				base.Log.InfoTag(4536129u, "Reset Personal Doc lib permission to be not shared from " + rootWeb.Url);
				try
				{
					((SPSecurableObject)val).BreakRoleInheritance(false);
					ULS.SendTraceTag(20817856u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "[DoMySite_PersonalDocLicPermissionReset]: SUCCEEDED to call [list.BreakRoleInheritance(false)] to BreakRoleInheritance!");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20817857u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "[DoMySite_PersonalDocLicPermissionReset]: FAILED to call [list.BreakRoleInheritance(false)] to BreakRoleInheritance!  Exception: {0}", ex.ToString());
					throw;
				}
				try
				{
					SPRoleAssignmentCollection roleAssignments = ((SPSecurableObject)val).RoleAssignments;
					while (((SPBaseCollection)roleAssignments).Count > 0)
					{
						roleAssignments.Remove(0);
					}
					ULS.SendTraceTag(20817858u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "[DoMySite_PersonalDocLicPermissionReset]: SUCCESSFUL to remove role assignments for list.");
					return;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(20817859u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "[DoMySite_PersonalDocLicPermissionReset]: FAILED to remove role assignments for list.  Exception: {0}", ex2.ToString());
					throw;
				}
			}
			base.Log.InfoTag(4536130u, "Personal Doc lib already has broken inheritance at web " + rootWeb.Url);
		}
		catch (Exception ex3)
		{
			base.Log.ErrorTag(4536131u, "Reset Personal Doc lib permission. Exception: " + ex3.ToString());
			throw;
		}
	}

	private void DoMySite_ContentFollowingUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.WebTemplateId == MySiteConstants.MySitePersonalWebTemplateId)
		{
			base.Log.InfoTag(2455072u, "Begin DoMySite_ContentFollowingUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
			ReactivateFeature(site.Features, MySiteConstants.MySiteContentFollowingListFeatureGuid, addIfMissing: true);
			rootWeb.Update();
			base.Log.InfoTag(2455073u, "End DoMySite_ContentFollowingUpgrade() [SPWeb Url=" + rootWeb.Url + "]");
		}
	}

	private void DoMySite_MicroBlogCtrlUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.WebTemplateId == MySiteConstants.MySitePersonalWebTemplateId)
		{
			base.Log.InfoTag(2455074u, "Begin MicrBlogCtrl Feature Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
			ReactivateFeature(site.Features, MySiteConstants.MySiteMicroBlogCtrlFeatureGuid, addIfMissing: true);
			base.Log.InfoTag(2455075u, "End   MicrBlogCtrl Feature Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
		}
	}

	private void DoMySite_MicroBlogListUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.WebTemplateId == MySiteConstants.MySitePersonalWebTemplateId)
		{
			base.Log.InfoTag(2455104u, "Begin MicroBlogList Feature Upgrade [SPWeb Url=" + rootWeb.Url + "]");
			ReactivateFeature(rootWeb.Features, MySiteConstants.MySiteMicroBlogListFeatureGuid, addIfMissing: true);
			base.Log.InfoTag(2455105u, "End   MicroBlogList Feature Upgrade [SPWeb Url=" + rootWeb.Url + "]");
		}
	}

	private void DoMySite_ContentFollowingListUpgrade(SPSite site, bool migrate)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		try
		{
			SPWeb rootWeb = site.RootWeb;
			if (rootWeb.WebTemplateId != MySiteConstants.MySitePersonalWebTemplateId)
			{
				return;
			}
			string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,PersonalSiteOnet_List_FollowedContent", (string)null, rootWeb.Language);
			SPList val = rootWeb.Lists.TryGetList(localizedString);
			if (val != null)
			{
				base.Log.InfoTag(2455106u, "DoMySite_ContentFollowingListUpgrade: Found Followed Content List");
				try
				{
					SPListItemCollection items = val.GetItems(new string[0]);
					if (migrate && ((SPBaseCollection)items).Count > 0)
					{
						base.Log.InfoTag(2455107u, "DoMySite_ContentFollowingListUpgrade: Migrating Followed Content Data (" + ((SPBaseCollection)items).Count + " items)");
						foreach (SPListItem item in (SPBaseCollection)items)
						{
							SPListItem val2 = item;
							using SPSocialDataStore sPSocialDataStore = new SPSocialDataStore(rootWeb);
							FollowedItem followedItem = new FollowedItem();
							SPSocialDataStore.ReadFollowedItem(val2, SocialDataStoreConstants.MigrateItemViewFields, followedItem);
							followedItem.ItemType = (FollowedItemType)(int)((SPItem)val2)["Type"];
							sPSocialDataStore.Follow(followedItem, new FollowedItemData(followedItem.Data), checkLimit: false);
						}
					}
				}
				catch (Exception ex)
				{
					base.Log.InfoTag(2455108u, "DoMySite_ContentFollowingListUpgrade: Error Migrating Followed Content Data: ", ex);
				}
				base.Log.InfoTag(2455109u, "DoMySite_ContentFollowingListUpgrade: Deleting Content Following list");
				val.AllowDeletion = true;
				val.Update();
				val.Delete();
			}
			DeactivateFeature(rootWeb.Features, MySiteConstants.MySiteContentFollowingListFeatureGuid);
			rootWeb.Update();
			DeactivateFeature(site.Features, MySiteConstants.MySiteContentFollowingListFeatureGuid);
		}
		catch (Exception ex2)
		{
			base.Log.InfoTag(2455110u, "DoMySite_ContentFollowingListUpgrade: Unexpected error: ", ex2);
		}
	}

	private void DoMySite_DeactivateFeaturesUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb == null || rootWeb.WebTemplateId != MySiteConstants.MySitePersonalWebTemplateId)
		{
			return;
		}
		base.Log.InfoTag(2455111u, "Begin Deactivate Features Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
		try
		{
			DeactivateFeature(site.Features, MySiteConstants.MySiteUnifiedQuickLaunchGuid);
			base.Log.InfoTag(2455112u, "Deactivated My Site Unified Quick Launch Feature (id=" + MySiteConstants.MySiteUnifiedQuickLaunchGuid.ToString() + ") on [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
			DeactivateFeature(site.Features, MySiteConstants.MySiteMasterGuid);
			base.Log.InfoTag(2455113u, "Deactivated My Site Master Feature (id=" + MySiteConstants.MySiteMasterGuid.ToString() + ") on [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
			DeactivateFeature(site.Features, MySiteConstants.OSearchHealthReportsFeatureGuid);
			base.Log.InfoTag(2455114u, "Deactivated My Site OSearchHealthReports Feature (id=" + MySiteConstants.OSearchHealthReportsFeatureGuid.ToString() + ") on [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
		}
		catch (Exception ex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("DoMySite_DeactivateFeaturesUpgrade: Unexpected error: ");
			stringBuilder.AppendLine("Exception Message: ");
			stringBuilder.Append(ex.Message);
			stringBuilder.AppendLine("Inner Exception: ");
			stringBuilder.Append(ex.InnerException);
			base.Log.ErrorTag(2455115u, stringBuilder.ToString());
		}
		finally
		{
			base.Log.InfoTag(2455116u, "End Deactivate Features Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
		}
	}

	private void DoMySite_SearchResultsUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.WebTemplateId == MySiteConstants.MySitePersonalWebTemplateId)
		{
			base.Log.InfoTag(2455117u, "Begin Search Results Page Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
			rootWeb.AllProperties["SRCH_TRAGET_RESULTS_PAGE"] = UrlUtility.EnsureTrailingSlash(SPUtility.GetLayoutsFolder(site)) + "OSSSearchResults.aspx";
			rootWeb.Update();
			base.Log.InfoTag(2455118u, "End Search Results Page Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
		}
	}

	private void DoMySite_ReactivateUnifiedNavigationFeatures(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.WebTemplateId == MySiteConstants.MySitePersonalWebTemplateId)
		{
			base.Log.InfoTag(2455119u, "Begin Reactivate Unified Navigation Features [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
			ReactivateFeature(rootWeb.Features, MySiteConstants.MySiteUnifiedNavigationGuid, addIfMissing: true);
			base.Log.InfoTag(2455120u, "End Reactivate Unified Navigation Features [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
		}
	}

	private void DoMySite_EnableShareByLink(SPSite site)
	{
		base.Log.InfoTag(2455121u, "DoMySite_EnableShareByLink: setting site.ShareByLinkEnabled to true");
		site.ShareByLinkEnabled = true;
	}

	private void DoMySite_MicroBlogListScopeUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.WebTemplateId == MySiteConstants.MySitePersonalWebTemplateId)
		{
			base.Log.InfoTag(2455122u, "Begin MicroBlogList Scope Upgrade [SPSite Url=" + site.Url + "]");
			UpgradeUtility.DeactivateFeature(base.Log, site.Features, MySiteConstants.MySiteMicroBlogListFeatureGuid);
			UpgradeUtility.ReactivateFeature(base.Log, rootWeb.Features, MySiteConstants.MySiteMicroBlogListFeatureGuid, addIfMissing: true);
			base.Log.InfoTag(2455123u, "End   MicroBlogList Scope Upgrade [SPSite Url=" + site.Url + "]");
		}
	}

	private void DoMySite_LogoUpgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb == null || rootWeb.WebTemplateId != MySiteConstants.MySitePersonalWebTemplateId)
		{
			return;
		}
		base.Log.InfoTag(2455124u, "Begin My Site Logo Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
		string siteLogoUrl = rootWeb.SiteLogoUrl;
		if (!string.IsNullOrEmpty(siteLogoUrl) && (siteLogoUrl.ToUpperInvariant().Contains("MYSITE_TITLEGRAPHIC.GIF") || siteLogoUrl.ToUpperInvariant().Contains("SITEICON.PNG")))
		{
			base.Log.InfoTag(2455125u, "Reopening web to insure it has not been changed by another process.");
			SPWeb val = rootWeb.Site.OpenWeb();
			try
			{
				val.SiteLogoUrl = "";
				val.Update();
				base.Log.InfoTag(2455126u, "Updated My Site Logo URL [SPSite Url=" + site.Url + "] [WebTemplateId=" + val.WebTemplateId + "]");
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		base.Log.InfoTag(2455127u, "End My Site Logo Upgrade [SPSite Url=" + site.Url + "] [WebTemplateId=" + rootWeb.WebTemplateId + "]");
	}

	private void DoMySite_DeleteOrMoveRecentNode(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb == null || rootWeb.WebTemplateId != MySiteConstants.MySitePersonalWebTemplateId)
		{
			return;
		}
		base.Log.InfoTag(2486947u, "Begin DoMySite_DeleteOrMoveRecentNode: [SPSite Url=" + site.Url + "]");
		SPNavigation navigation = rootWeb.Navigation;
		SPNavigationNode val = MySiteUpgraderBase.TryGetQuickLaunchNodeById(navigation, 1033);
		if (val != null)
		{
			if (((SPBaseCollection)val.Children).Count == 0)
			{
				base.Log.InfoTag(2486976u, "DoMySite_DeleteOrMoveRecentNode: QuickLanch has no elemements, removing recent node.");
				rootWeb.Navigation.QuickLaunch.Delete(val);
			}
			else
			{
				base.Log.InfoTag(2486977u, "DoMySite_DeleteOrMoveRecentNode: QuickLanch has elemements, moving recent node to end.");
				val.MoveToLast(rootWeb.Navigation.QuickLaunch);
			}
		}
		else
		{
			base.Log.InfoTag(2486978u, "DoMySite_DeleteOrMoveRecentNode: recent node not found.");
		}
		base.Log.InfoTag(2486979u, "End DoMySite_DeleteOrMoveRecentNode: [SPSite Url=" + site.Url + "]");
	}
}
