using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SmallBusinessWebsiteFeatureHandler : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(4048320u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "SmallBusinessWebsite Feature activation event handled.");
		try
		{
			SmallBusinessWebsiteFeatureActions actions = new SmallBusinessWebsiteFeatureActions();
			actions.ExecuteActions(properties, enableTaxonomyActions: false, delegate
			{
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				if (!actions.CanActivate)
				{
					string text = Resources.GetString("SmallBusinessWebsiteFeatureCannotBeActivated");
					ULS.SendTraceTag(1360259u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, text);
					throw new SPException(text);
				}
				actions.DeactivateFeatures();
				actions.DisableModerationAndCheckout();
				actions.ActivateFeatures();
				actions.ReplaceCustomSiteActionFile();
				actions.CreateMasterPagePreviewsView();
				actions.HideToggleShowHideButton();
				actions.ChangeWelcomeUrl(useTempLocation: true);
				actions.ModifyComposedLooksList();
				actions.ModifyPagesGalleryView();
				actions.CreateSiteElementsList();
				actions.ConfigureHtmlFieldSecurity();
				actions.DeleteExistingPages();
				actions.SetWebsiteTitle();
				actions.LockMobileChannels();
				actions.ChangeMasterPage();
				actions.SetDefaultPageLayout();
				actions.SetAvailableWebTemplates();
				actions.RemoveWorkflows();
				actions.RemoveContentTypeBindings();
				actions.DeletePageLayouts();
				actions.DeleteLists();
				actions.EnsureSiteAssetsLibrary();
				actions.ConfigureInstalledDesignsFolders();
				actions.DisableCheckout();
				actions.ConfigAnonymousAccess();
				actions.ActivateSiteServicesAddinsFeature();
				actions.DeleteMasterPreviewFiles();
				actions.ChangeWelcomeUrl(useTempLocation: false);
				actions.EnableBlog();
				actions.SetFriendlyUrlFlagOnSearchResultsPage();
				actions.DeleteColorThemes();
				actions.UpdateComposedLooksEntries();
				actions.EnableSimpleFileSharing();
				actions.ActivateSecondPhaseFeature();
				actions.EnableEventReceiver();
				actions.UpdateWeb();
			});
			ULS.SendTraceTag(4048321u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "SmallBusinessWebsite Feature activation completed successfully.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4048322u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "SmallBusinessWebsite Feature activation failed. Exception: {0}.", ex);
			throw;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		CommonUtilities.ConfirmNotNull(upgradeActionName, "upgradeActionName");
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		string text = ((val == null) ? string.Empty : val.Url);
		ULS.SendTraceTag(4048323u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "SmallBusinessWebsite Feature upgrading event handled. Upgrader action: {0}. Site: {1}", upgradeActionName, text);
		try
		{
			SmallBusinessWebsiteFeatureActions actions = new SmallBusinessWebsiteFeatureActions();
			actions.ExecuteActions(properties, enableTaxonomyActions: false, delegate
			{
				SPLog instance = SPLog.GetInstance(typeof(SmallBusinessWebsiteFeatureHandler));
				instance.Info("Running upgrader for {0}...", new object[1] { upgradeActionName });
				switch (upgradeActionName)
				{
				case "DeactivateFeatures":
					actions.DeactivateFeatures();
					break;
				case "DeleteWebParts":
					actions.DeleteWebParts();
					break;
				case "DeletePageLayouts":
					actions.DeletePageLayouts();
					break;
				case "ReplaceCustomSiteActionFile":
					actions.ReplaceCustomSiteActionFile();
					break;
				case "EnsureSiteAssetLibraryAndDeleteEmptyGuidFolder":
					actions.EnsureSiteAssetsLibrary();
					actions.AddInstalledDesignsToThemesFolder();
					actions.DeleteEmptyGuidFolder();
					break;
				case "ActivateContactsList":
					actions.ActivateFeatures();
					break;
				case "AddDefaultSiteElements":
					actions.UpgradeDefaultSiteElements();
					break;
				case "UpdateComposedLooksIncludeInPackageField":
					actions.UpdateComposedLooksIncludeInPackage();
					break;
				case "SetFriendlyUrlFlagOnPages":
					actions.SetFriendlyUrlFlagOnPages(instance);
					break;
				case "UpgradeDesigns":
					actions.DeleteColorThemes();
					actions.UpdateComposedLooksEntries();
					break;
				case "EnableBlog":
					actions.EnableBlog();
					break;
				case "AddSearchResultsFriendlyUrl":
					actions.InitTaxonomySessionAndTermset();
					actions.AddFriendlyUrl(SmallBusinessWebsiteFeature.SearchResultsPagePhysicalUrl, SmallBusinessWebsiteFeature.SearchResultsPageFriendlyUrl);
					break;
				case "RemoveSearchResultsFriendlyUrl":
					actions.InitTaxonomySessionAndTermset();
					actions.RemoveFriendlyUrl(SmallBusinessWebsiteFeature.SearchResultsPagePhysicalUrl, SmallBusinessWebsiteFeature.SearchResultsPageFriendlyUrl);
					break;
				case "FixPermissionsOnCustomSiteActionFile":
					actions.ReplaceCustomSiteActionFile();
					break;
				case "UpgradeBlogToPublishing":
					actions.InitTaxonomySessionAndTermset();
					actions.UpdateBlogToPublishing();
					actions.CommitTermStoreChanges();
					break;
				case "UseRemoteAPIsPermissionSetting":
					actions.UseRemoteAPIsPermissionSetting();
					break;
				case "EnableSimpleFileSharing":
					actions.EnableSimpleFileSharing();
					actions.UpdateWeb();
					break;
				case "EnableEventReceiver":
					actions.EnableEventReceiver();
					break;
				}
			});
			ULS.SendTraceTag(4048324u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "SmallBusinessWebsite Feature upgrade completed successfully. Upgrader action: {0}. Site: {1}", upgradeActionName, text);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4048325u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "SmallBusinessWebsite Feature upgrade failed. Exception: {0}. Upgrader action: {1}. Site: {2}", ex, upgradeActionName, text);
			throw;
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}
}
