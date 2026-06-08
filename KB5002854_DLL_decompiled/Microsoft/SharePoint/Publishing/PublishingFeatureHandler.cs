using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class PublishingFeatureHandler : SPFeatureReceiver
{
	private const string ChromeMasterUrlProperty = "ChromeMasterUrl";

	internal const string DefaultChromeMasterUrl = null;

	private const string WelcomePageUrlProperty = "WelcomePageUrl";

	internal const string DefaultWelcomePageUrl = null;

	private const string PagesListUrlNameProperty = "PagesListUrl";

	internal const string DefaultPagesListUrlName = null;

	private const string AvailableWebTemplatesProperty = "AvailableWebTemplates";

	internal const string DefaultAvailableWebTemplates = null;

	private const string AvailablePageLayoutsProperty = "AvailablePageLayouts";

	internal const string DefaultAvailablePageLayouts = null;

	private const string DefaultPageLayoutProperty = "DefaultPageLayout";

	internal const string DefaultDefaultPageLayout = null;

	private const string NewPageUrlTokenProperty = "NewPageUrlToken";

	internal const string DefaultNewPageUrlToken = null;

	private const string AllowSpacesInNewPageNameProperty = "AllowSpacesInNewPageName";

	internal const bool DefaultAllowSpacesInNewPageName = false;

	private const string AlternateCssUrl = "AlternateCssUrl";

	internal const string DefaultAlternateCssUrl = null;

	internal const string SimplePublishingProperty = "SimplePublishing";

	private const string VersioningOnPagesProperty = "VersioningOnPages";

	private const ProvisioningHelper.VersioningSettings DefaultVersioningOnPages = ProvisioningHelper.VersioningSettings.MajorAndMinor;

	internal const ProvisioningHelper.VersioningSettings ComplexPublishingVersioningOnPages = ProvisioningHelper.VersioningSettings.MajorAndMinor;

	private const string VersioningOnDocumentsProperty = "VersioningOnDocuments";

	private const ProvisioningHelper.VersioningSettings DefaultVersioningOnDocuments = ProvisioningHelper.VersioningSettings.Major;

	internal const ProvisioningHelper.VersioningSettings ComplexPublishingVersioningOnDocuments = ProvisioningHelper.VersioningSettings.MajorAndMinor;

	private const string VersioningOnImagesProperty = "VersioningOnImages";

	private const ProvisioningHelper.VersioningSettings DefaultVersioningOnImages = ProvisioningHelper.VersioningSettings.Major;

	internal const ProvisioningHelper.VersioningSettings ComplexPublishingVersioningOnImages = ProvisioningHelper.VersioningSettings.MajorAndMinor;

	private const string EnableModerationOnPagesProperty = "EnableModerationOnPages";

	private const bool DefaultEnableModerationOnPages = false;

	internal const bool ComplexPublishingEnableModerationOnPages = true;

	private const string EnableModerationOnDocumentsProperty = "EnableModerationOnDocuments";

	private const bool DefaultEnableModerationOnDocuments = false;

	internal const bool ComplexPublishingEnableModerationOnDocuments = true;

	private const string EnableModerationOnImagesProperty = "EnableModerationOnImages";

	private const bool DefaultEnableModerationOnImages = false;

	internal const bool ComplexPublishingEnableModerationOnImages = true;

	private const string EnableApprovalWorkflowOnPagesProperty = "EnableApprovalWorkflowOnPages";

	private const bool DefaultEnableApprovalWorkflowOnPages = false;

	internal const bool ComplexPublishingEnableApprovalWorkflowOnPages = true;

	private const string EnableApprovalWorkflowOnDocumentsProperty = "EnableApprovalWorkflowOnDocuments";

	private const bool DefaultEnableApprovalWorkflowOnDocuments = false;

	internal const bool ComplexPublishingEnableApprovalWorkflowOnDocuments = true;

	private const string EnableApprovalWorkflowOnImagesProperty = "EnableApprovalWorkflowOnImages";

	private const bool DefaultEnableApprovalWorkflowOnImages = false;

	internal const bool ComplexPublishingEnableApprovalWorkflowOnImages = true;

	private const string RequireCheckoutOnPagesProperty = "RequireCheckoutOnPages";

	private const bool DefaultRequireCheckoutOnPages = true;

	internal const bool ComplexPublishingRequireCheckoutOnPages = true;

	private const string RequireCheckoutOnDocumentsProperty = "RequireCheckoutOnDocuments";

	private const bool DefaultRequireCheckoutOnDocuments = false;

	internal const bool ComplexPublishingRequireCheckoutOnDocuments = true;

	private const string RequireCheckoutOnImagesProperty = "RequireCheckoutOnImages";

	private const bool DefaultRequireCheckoutOnImages = false;

	internal const bool ComplexPublishingRequireCheckoutOnImages = true;

	private const string EnableSchedulingOnPagesProperty = "EnableSchedulingOnPages";

	private const bool DefaultEnableSchedulingOnPages = false;

	internal const bool ComplexPublishingEnableSchedulingOnPages = true;

	private const string EnableSchedulingOnDocumentsProperty = "EnableSchedulingOnDocuments";

	private const bool DefaultEnableSchedulingOnDocuments = false;

	internal const bool ComplexPublishingEnableSchedulingOnDocuments = true;

	private const string EnableSchedulingOnImagesProperty = "EnableSchedulingOnImages";

	private const bool DefaultEnableSchedulingOnImages = false;

	internal const bool ComplexPublishingEnableSchedulingOnImages = true;

	internal const string MigrationOverrideProperty = "MigrationOverride";

	private const bool DefaultMigrationOverride = false;

	private const string VariationsUpgraderName = "EnsureVariationsInfrastructure";

	private const string Error404UpgradeName = "Activate404ErrorPage";

	private const string DisableMinimalDownloadUpgraderName = "DisableMinimalDownload";

	private const string DisableSaveSiteAsTemplate = "DisableSaveSiteAsTemplate";

	internal const string DefaultErrorPageFilename = "PageNotFoundError.aspx";

	internal const string DefaultErrorPageLayout = "ErrorLayout.aspx";

	internal static void VerifyPublishingDependencies(SPWeb currentWeb)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotAppWeb(currentWeb);
		CommonUtilities.ConfirmNotCentralAdminWebApp(currentWeb);
		if (currentWeb.Site.Features[FeatureIds.PublishingResources] == null || currentWeb.Site.Features[FeatureIds.OfficePublishingSite] == null)
		{
			throw new SPException(Resources.GetFormattedString("NoPreReqFeatureForPublishing", Resources.GetBrandString("PublishingUberSiteFeatureTitle")));
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature, "receiverProperties.Feature");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature.Parent, "receiverProperties.Feature.Parent");
		ULS.SendTraceTag(828860532u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Publishing Feature activation event handled.");
		try
		{
			SPWeb currentWeb = (SPWeb)receiverProperties.Feature.Parent;
			CmsSecurityUtilities.EnsureEvaluationNotExpired();
			CmsSecurityUtilities.RunWithWebCulture(currentWeb, delegate
			{
				VerifyPublishingDependencies(currentWeb);
				SPFeaturePropertyCollection properties = receiverProperties.Feature.Properties;
				SPFeatureProperty val = properties["ChromeMasterUrl"];
				string chromeUrl = ((val == null) ? null : val.Value);
				SPFeatureProperty val2 = properties["WelcomePageUrl"];
				string welcomePageUrl = ((val2 == null) ? null : val2.Value);
				SPFeatureProperty val3 = properties["PagesListUrl"];
				string text = ((val3 == null) ? null : val3.Value);
				SPFeatureProperty val4 = properties["AvailableWebTemplates"];
				string availableWebTemplates = ((val4 == null) ? null : val4.Value);
				SPFeatureProperty val5 = properties["AvailablePageLayouts"];
				string availablePageLayouts = ((val5 == null) ? null : val5.Value);
				SPFeatureProperty val6 = properties["DefaultPageLayout"];
				string defaultPageLayout = ((val6 == null) ? null : val6.Value);
				SPFeatureProperty val7 = properties["NewPageUrlToken"];
				string newPageUrlToken = ((val7 == null) ? null : val7.Value);
				SPFeatureProperty val8 = properties["AlternateCssUrl"];
				string alternateCssUrl = ((val8 == null) ? null : val8.Value);
				bool propertyValue = false;
				bool propertyValue2 = false;
				bool propertyValue3 = false;
				bool propertyValue4 = false;
				bool propertyValue5 = false;
				bool propertyValue6 = false;
				bool propertyValue7 = true;
				bool propertyValue8 = false;
				bool propertyValue9 = false;
				bool propertyValue10 = false;
				bool propertyValue11 = false;
				bool propertyValue12 = false;
				ProvisioningHelper.VersioningSettings propertyValue13 = ProvisioningHelper.VersioningSettings.MajorAndMinor;
				ProvisioningHelper.VersioningSettings propertyValue14 = ProvisioningHelper.VersioningSettings.Major;
				ProvisioningHelper.VersioningSettings propertyValue15 = ProvisioningHelper.VersioningSettings.Major;
				bool propertyValue16 = false;
				SPFeatureProperty val9 = properties["SimplePublishing"];
				if (val9 != null && !Convert.ToBoolean(val9.Value))
				{
					propertyValue = true;
					propertyValue2 = true;
					propertyValue3 = true;
					propertyValue4 = true;
					propertyValue5 = true;
					propertyValue6 = true;
					propertyValue7 = true;
					propertyValue8 = true;
					propertyValue9 = true;
					propertyValue10 = true;
					propertyValue11 = true;
					propertyValue12 = true;
					propertyValue13 = ProvisioningHelper.VersioningSettings.MajorAndMinor;
					propertyValue14 = ProvisioningHelper.VersioningSettings.MajorAndMinor;
					propertyValue15 = ProvisioningHelper.VersioningSettings.MajorAndMinor;
				}
				SPFeatureProperty versioningFeatureParameter = ProvisioningHelper.GetVersioningFeatureParameter("VersioningOnPages", properties, ref propertyValue13, propertyValue13);
				SPFeatureProperty versioningFeatureParameter2 = ProvisioningHelper.GetVersioningFeatureParameter("VersioningOnDocuments", properties, ref propertyValue14, propertyValue14);
				SPFeatureProperty versioningFeatureParameter3 = ProvisioningHelper.GetVersioningFeatureParameter("VersioningOnImages", properties, ref propertyValue15, propertyValue15);
				SPFeatureProperty boolFeatureParameter = ProvisioningHelper.GetBoolFeatureParameter("EnableModerationOnPages", properties, ref propertyValue, propertyValue);
				SPFeatureProperty boolFeatureParameter2 = ProvisioningHelper.GetBoolFeatureParameter("EnableModerationOnDocuments", properties, ref propertyValue2, propertyValue2);
				SPFeatureProperty boolFeatureParameter3 = ProvisioningHelper.GetBoolFeatureParameter("EnableModerationOnImages", properties, ref propertyValue3, propertyValue3);
				ProvisioningHelper.GetBoolFeatureParameter("EnableApprovalWorkflowOnPages", properties, ref propertyValue4, propertyValue4);
				ProvisioningHelper.GetBoolFeatureParameter("EnableApprovalWorkflowOnDocuments", properties, ref propertyValue5, propertyValue5);
				ProvisioningHelper.GetBoolFeatureParameter("EnableApprovalWorkflowOnImages", properties, ref propertyValue6, propertyValue6);
				ProvisioningHelper.GetBoolFeatureParameter("RequireCheckoutOnPages", properties, ref propertyValue7, propertyValue7);
				ProvisioningHelper.GetBoolFeatureParameter("RequireCheckoutOnDocuments", properties, ref propertyValue8, propertyValue8);
				ProvisioningHelper.GetBoolFeatureParameter("RequireCheckoutOnImages", properties, ref propertyValue9, propertyValue9);
				ProvisioningHelper.GetBoolFeatureParameter("EnableSchedulingOnPages", properties, ref propertyValue10, propertyValue10);
				ProvisioningHelper.GetBoolFeatureParameter("EnableSchedulingOnDocuments", properties, ref propertyValue11, propertyValue11);
				ProvisioningHelper.GetBoolFeatureParameter("EnableSchedulingOnImages", properties, ref propertyValue12, propertyValue12);
				ProvisioningHelper.GetBoolFeatureParameter("MigrationOverride", properties, ref propertyValue16, propertyValue16);
				bool propertyValue17 = false;
				ProvisioningHelper.GetBoolFeatureParameter("AllowSpacesInNewPageName", properties, ref propertyValue17, defaultValue: false);
				ProvisioningHelper.ValidateSchedulingParameterDependencies(text, propertyValue10, ref propertyValue, boolFeatureParameter, ref propertyValue13, versioningFeatureParameter);
				ProvisioningHelper.ValidateSchedulingParameterDependencies("SiteCollectionDocuments", propertyValue11, ref propertyValue2, boolFeatureParameter2, ref propertyValue14, versioningFeatureParameter2);
				ProvisioningHelper.ValidateSchedulingParameterDependencies("SiteCollectionImages", propertyValue12, ref propertyValue3, boolFeatureParameter3, ref propertyValue15, versioningFeatureParameter3);
				ULS.SendTraceTag(892612725u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Calling AreaProvisioner.Provision().");
				AreaProvisioner areaProvisioner = new AreaProvisioner(currentWeb, chromeUrl, text, welcomePageUrl, availableWebTemplates, availablePageLayouts, defaultPageLayout, newPageUrlToken, string.Empty, alternateCssUrl, propertyValue13, propertyValue14, propertyValue15, propertyValue, propertyValue2, propertyValue3, propertyValue4, propertyValue5, propertyValue6, propertyValue7, propertyValue8, propertyValue9, propertyValue10, propertyValue11, propertyValue12, propertyValue17);
				if (!propertyValue16)
				{
					areaProvisioner.Provision();
				}
				else
				{
					areaProvisioner.Provision(propertyValue16);
				}
				ReActivateLayoutsFeatureIfNeeded(currentWeb);
				currentWeb.AllProperties["__PublishingFeatureActivated"] = true.ToString(CultureInfo.InvariantCulture);
				DisableMdsIfNeeded(currentWeb);
				currentWeb.Update();
				if (currentWeb.Site.CompatibilityLevel >= 15 && currentWeb.IsRootWeb)
				{
					ULS.SendTraceTag(1451725u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Activating 404 error pages from Publishing feature. CompatibilityLevel:'{0}'", currentWeb.Site.CompatibilityLevel);
					Activate404Error(currentWeb, upgrade: false);
				}
				ULS.SendTraceTag(828860533u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Publishing Feature activation completed successfully.");
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926248820u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Publishing Feature activation failed. Exception: {0}.", ex.ToString());
			throw;
		}
	}

	internal static void ReActivateLayoutsFeatureIfNeeded(SPWeb currentWeb)
	{
		CommonUtilities.RunWithElevatedSiteAndWebEx(currentWeb.Site, currentWeb, allowUnsafeUpdates: true, isImpersonationStateCheckBypassed: false, delegate(SPSite elevatedSite, SPWeb elevatedWeb, bool refreshSite)
		{
			SPWeb val = null;
			val = ((!elevatedWeb.IsRootWeb) ? elevatedSite.RootWeb : currentWeb);
			LanguageLayoutsHandler languageLayoutsHandler = new LanguageLayoutsHandler(val);
			ICollection<SPLanguage> newLanguages = languageLayoutsHandler.GetNewLanguages();
			if (newLanguages.Count > 0)
			{
				ULS.SendTraceTag(4798240u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "New languages added, re-activating PublishingLayouts: '{0}'", val.Url);
				val.Site.Features.Add(FeatureIds.PublishingLayouts, true);
				languageLayoutsHandler.AddLanguages(newLanguages);
				val.Update();
			}
		});
	}

	private static bool DisableMdsIfNeeded(SPWeb currentWeb)
	{
		bool result = false;
		if (currentWeb.Site.CompatibilityLevel >= 15 && CommonUtilities.IsMdsEnabled(currentWeb))
		{
			ULS.SendTraceTag(1890049u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "MDS is enabled for the site, and it is being disabled.");
			CommonUtilities.DisableMds(currentWeb);
			currentWeb.AllProperties["__PublishingFeatureMdsDisabled"] = true.ToString(CultureInfo.InvariantCulture);
			result = true;
		}
		return result;
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		ULS.SendTraceTag(828860534u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Web Publishing Feature deactivation event handled.");
		try
		{
			SPWeb val = (SPWeb)properties.Feature.Parent;
			val.AllProperties["__PublishingFeatureActivated"] = false.ToString(CultureInfo.InvariantCulture);
			if (CommonUtilities.GetBooleanProperty(val.AllProperties, "__PublishingFeatureMdsDisabled", defaultValue: false))
			{
				ULS.SendTraceTag(1890050u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "MDS was disabled by Publishing when activated. Re-enabling MDS for the site.");
				val.AllProperties.Remove("__PublishingFeatureMdsDisabled");
				CommonUtilities.EnableMds(val);
			}
			val.Update();
			ULS.SendTraceTag(892612727u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Calling AreaProvisioner.Unprovision().");
			AreaProvisioner areaProvisioner = new AreaProvisioner(val, "", PublishingWeb.GetPagesListName(val), "", "", "", string.Empty, string.Empty, string.Empty, "", ProvisioningHelper.VersioningSettings.None, ProvisioningHelper.VersioningSettings.None, ProvisioningHelper.VersioningSettings.None, enableModerationOnPages: false, enableModerationOnDocuments: false, enableModerationOnImages: false, enableApprovalWorkflowOnPages: false, enableApprovalWorkflowOnDocuments: false, enableApprovalWorkflowOnImages: false, requireCheckoutOnPages: false, requireCheckoutOnDocuments: false, requireCheckoutOnImages: false, enableSchedulingOnPages: false, enableSchedulingOnDocuments: false, enableSchedulingOnImages: false, allowSpacesInNewPageName: false);
			areaProvisioner.Unprovision();
			ULS.SendTraceTag(892612728u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Web Publishing Feature successfully deactivated.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926248821u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Publishing Feature DeActivation failed. Exception: {0}.", ex.ToString());
			throw;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(896219507u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Installing Publishing Feature.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(896219508u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Uninstalling Publishing Feature.");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		CommonUtilities.ConfirmNotNull(upgradeActionName, "upgradeActionName");
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			return;
		}
		SPLog log = SPLog.GetInstance(typeof(PublishingFeatureHandler));
		switch (upgradeActionName)
		{
		case "Activate404ErrorPage":
			if (val.IsRootWeb)
			{
				ULS.SendTraceTag(1435353u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Upgrading Publishing feature, will trigger Error404Activation installation. CompatibilityLevel:'{0}'.", val.Site.CompatibilityLevel);
				Activate404Error(val, upgrade: true);
			}
			break;
		case "DisableMinimalDownload":
			if (DisableMdsIfNeeded(val))
			{
				val.Update();
			}
			break;
		case "DisableSaveSiteAsTemplate":
			if (ProvisioningHelper.DisableSaveSiteAsTemplateOnWeb(val))
			{
				val.Update();
			}
			break;
		case "EnsureVariationsInfrastructure":
		{
			PublishingWeb currentArea = PublishingWeb.GetPublishingWeb(val);
			if (currentArea != null && currentArea.IsInVariationHierarchy && !string.IsNullOrEmpty(currentArea.VariationGroupId))
			{
				log.Info($"PublishingWeb {val.ServerRelativeUrl} will be upgraded");
				CommonUtilities.RunWithElevatedSiteAndWebEx(val.Site, val, allowUnsafeUpdates: true, isImpersonationStateCheckBypassed: false, delegate(SPSite elevatedSite, SPWeb elevatedWeb, bool refreshSite)
				{
					using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(elevatedSite);
					SPWeb rootWeb = elevatedSite.RootWeb;
					RelationshipsListUpgrader relationshipsListUpgrader = new RelationshipsListUpgrader(log);
					if (currentArea.IsMarkedAsInVariationSourceHierarchy)
					{
						relationshipsListUpgrader.UpgradeEntriesWithGroupId(elevatedSite, currentArea, variationSettings);
					}
					log.Info(string.Format(CultureInfo.InvariantCulture, "Creating list entries for {0}", new object[1] { currentArea.Url }));
					Guid pagesGroupId;
					if (currentArea.IsMarkedAsInVariationSourceHierarchy)
					{
						log.Info(string.Format(CultureInfo.InvariantCulture, "Nominating resource list because current web {0} is in the source hierarchy", new object[1] { currentArea.Url }));
						NominateSourceLists(currentArea);
						EnsureListGroupIds(currentArea, out pagesGroupId);
					}
					else
					{
						string serverRelativeUrlFromFullUrl = CommonUtilities.GetServerRelativeUrlFromFullUrl(variationSettings.SourceLabel.TopWebUrl);
						log.Info(string.Format(CultureInfo.InvariantCulture, "Fetching list groupid from source web {0}", new object[1] { serverRelativeUrlFromFullUrl }));
						SPWeb val2 = elevatedSite.OpenWeb(serverRelativeUrlFromFullUrl);
						try
						{
							PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val2);
							EnsureListGroupIds(publishingWeb, out pagesGroupId);
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					CreateListRelationship(rootWeb, currentArea, currentArea.PagesList, pagesGroupId);
				});
			}
			else
			{
				log.Info($"PublishingWeb {val.ServerRelativeUrl} will not be upgraded because it is not in a variation hierarchy");
			}
			break;
		}
		}
	}

	private static void NominateSourceLists(PublishingWeb currentArea)
	{
		if (currentArea != null && currentArea.PagesList != null)
		{
			MultiLingualResourceList.NominateResource(currentArea.PagesList, updateRootFolder: true);
		}
	}

	private static void EnsureListGroupIds(PublishingWeb currentArea, out Guid pagesGroupId)
	{
		pagesGroupId = Guid.Empty;
		if (currentArea != null && currentArea.PagesList != null)
		{
			MultiLingualResourceList multiLingualResourceList = new MultiLingualResourceList(currentArea.PagesList);
			pagesGroupId = multiLingualResourceList.EnsureVariationGroupId(out var _);
		}
	}

	private static void CreateListRelationship(SPWeb rootWeb, PublishingWeb parentArea, SPList resourceList, Guid groupId)
	{
		if (resourceList == null || parentArea == null)
		{
			string text = ((resourceList == null) ? "resource list" : "parent area");
			ULS.SendTraceTag(1078050u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingFeatureHandler::CreateListRelationship : No relationship created since {0} is null", text);
			return;
		}
		if (groupId == Guid.Empty)
		{
			ULS.SendTraceTag(1078051u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingFeatureHandler::CreateListRelationship : No relationship created for list '{0}' since the groupId is null or empty.", resourceList.RootFolder.Url);
			return;
		}
		VariationLabel label = parentArea.Label;
		if (label == null)
		{
			ULS.SendTraceTag(1078080u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingFeatureHandler::CreateListRelationship : No relationship created for list '{0}' since the target label is null.", resourceList.RootFolder.Url);
		}
		else
		{
			RelationshipListUtility.AddRelationshipListEntry(rootWeb, groupId, resourceList.RootFolder.ServerRelativeUrl, parentArea.Web.ServerRelativeUrl, RelationshipType.SPList, string.Empty, label.ItemUniqueId, VariationCreationStatus.Completed);
		}
	}

	internal static void Activate404Error(SPWeb currentWeb, bool upgrade)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		ULS.SendTraceTag(1435354u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingFeature, start activating 404 errors for site: {0}", currentWeb.Url);
		if (!currentWeb.IsRootWeb)
		{
			ULS.SendTraceTag(1435355u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingFeature, Current web is not root web, will not activate 404 error pages.");
			return;
		}
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(currentWeb);
		if (upgrade && publishingWeb == null)
		{
			ULS.SendTraceTag(1435356u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "PublishingFeature, Unable to retrieve ErrorPage list: '{0}'. Custom error pages may not be activated if the '{1}' list have been moved or renamed.", currentWeb.Url, Resources.GetString(ResourceFileType.Templates, "List_Pages_UrlName"));
			return;
		}
		CommonUtilities.ConfirmNotNull(publishingWeb, "publishingWeb");
		string url = publishingWeb.PagesList.RootFolder.Url;
		SPContentType val = currentWeb.AvailableContentTypes[ContentTypeId.ErrorPage];
		checked
		{
			if (val == null)
			{
				ULS.SendTraceTag(2376927u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "PublishingFeature, creating error page content type.");
				val = new SPContentType(ContentTypeId.ErrorPage, publishingWeb.Web.ContentTypes, SPUtility.GetLocalizedString("$Resources:cmscore,contenttype_errorpage_name;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
				val.Description = SPUtility.GetLocalizedString("$Resources:cmscore,contenttype_errorpage_description;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				val.Group = SPUtility.GetLocalizedString("$Resources:cmscore,group_pagelayoutcontenttypes;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				publishingWeb.Web.ContentTypes.Add(val);
				val.Update();
			}
			CommonUtilities.ConfirmNotNull(val, "contentType");
			string text = "PageNotFoundError.aspx";
			SPFile file = currentWeb.GetFile(CommonUtilities.ConcatUrls(url, text));
			SPListItem val2 = null;
			if (file != null && file.Exists)
			{
				val2 = currentWeb.GetListItem(file.ServerRelativeUrl);
				CommonUtilities.ConfirmNotNull(val2, "errorPageListItem");
				ULS.SendTraceTag(1435357u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Existing page found at the path {0}. Re-using the existing page as the default Error Page.", file.ServerRelativeUrl);
			}
			else
			{
				val2 = CreateErrorPage(publishingWeb, text, val);
			}
			if (val2 != null)
			{
				string text2 = CommonUtilities.ConcatUrls(currentWeb.ServerRelativeUrl, val2.Url);
				ULS.SendTraceTag(2376928u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "HtmlDesign, Setting file not found page to '{0}'", text2);
				publishingWeb.Navigation.ExcludeFromNavigation(useGlobal: false, val2.UniqueId);
				publishingWeb.Navigation.ExcludeFromNavigation(useGlobal: true, val2.UniqueId);
				publishingWeb.Update();
				((StringDictionary)(object)currentWeb.Properties)["vti_filenotfoundpage"] = text2;
				currentWeb.Properties.Update();
			}
			ULS.SendTraceTag(1435358u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "HtmlDesign, end activating 404 errors");
		}
	}

	private static SPListItem CreateErrorPage(PublishingWeb publishingWeb, string pageName, SPContentType contentType)
	{
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		PublishingSite publishingSite = new PublishingSite(publishingWeb.Web.Site);
		PageLayoutCollection pageLayouts = publishingSite.GetPageLayouts(excludeObsolete: true);
		if (pageLayouts.Count > 0)
		{
			PageLayout pageLayout = pageLayouts["_catalogs/masterpage/ErrorLayout.aspx"];
			CommonUtilities.ConfirmNotNull(pageLayout, "defaultLayout");
			if (!((object)contentType).Equals((object)pageLayout.AssociatedContentType))
			{
				SPListItem val = pageLayout.ListItem;
				SPFile file = pageLayout.File;
				if (val.ParentList.ForceCheckout)
				{
					Guid uniqueId = val.UniqueId;
					if ((int)file.CheckOutType != 2)
					{
						ULS.SendTraceTag(2376929u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "LayoutFile already checked out, will not create new file not found page: '{0}'", publishingSite.RootWeb.Url);
						return null;
					}
					file.CheckOut();
					val = val.ParentList.GetItemByUniqueId(uniqueId);
				}
				pageLayout = new PageLayout(val);
				pageLayout.AssociatedContentType = contentType;
				pageLayout.Update();
				CheckinAndPublish(file, pageLayout.ListItem, file.Url);
			}
			PublishingPage publishingPage = publishingWeb.AddPublishingPage(pageName, pageLayout);
			if (publishingPage != null)
			{
				SPListItem listItem = publishingPage.ListItem;
				listItem[new Guid("fa564e0f-0c70-4ab9-b863-0177e6ddd247")] = Resources.GetString("ErrorPageTitle");
				listItem[FieldId.PublishingPageContent] = string.Format(CultureInfo.InvariantCulture, "<h2>{0}</h2><p>&#160;</p><p>{1}</p>", new object[2]
				{
					Resources.GetString("ErrorPageContentTitle"),
					Resources.GetFormattedString("ErrorPageContent", publishingWeb.Web.ServerRelativeUrl)
				});
				listItem[FieldId.IsFurlPage] = true;
				((SPItem)listItem).Update();
				SPFile file2 = listItem.File;
				CheckinAndPublish(file2, listItem, publishingPage.Url);
				return listItem;
			}
			throw new SPException(Resources.GetFormattedString("ErrorPageFeatureErrorCreatePageFailed", publishingWeb.Url, pageName));
		}
		throw new InvalidOperationException(Resources.GetFormattedString("ErrorPageNoLayoutsFound", publishingSite.Site.Url));
	}

	private static void CheckinAndPublish(SPFile file, SPListItem listItem, string url)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		bool enableMinorVersions = listItem.ParentList.EnableMinorVersions;
		if ((int)file.CheckOutType != 2)
		{
			file.CheckIn(string.Empty, (SPCheckinType)(!enableMinorVersions));
			ULS.SendTraceTag(2376930u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Checked in error resource at {0}", url);
		}
		if (enableMinorVersions)
		{
			file.Publish(string.Empty);
			ULS.SendTraceTag(2376931u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Published error resource at {0}", url);
		}
		if (listItem.ParentList.EnableModeration && listItem.ModerationInformation != null)
		{
			file.Approve(string.Empty);
			ULS.SendTraceTag(1435361u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Approved error page at {0}", url);
		}
		ULS.SendTraceTag(1435362u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Created new default error resource at {0}", url);
	}
}
