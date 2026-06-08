using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.Upgrade;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class PublishingResourcesFeatureHandler : SPFeatureReceiver
{
	private const string AllowRssOnSite = "AllowRss";

	internal const bool DefaultAllowRssOnSite = true;

	private const string SimplePublishingProperty = "SimplePublishing";

	private const string VersioningOnDocumentsProperty = "VersioningOnDocuments";

	internal const ProvisioningHelper.VersioningSettings DefaultVersioningOnDocuments = ProvisioningHelper.VersioningSettings.Major;

	private const ProvisioningHelper.VersioningSettings ComplexPublishingVersioningOnDocuments = ProvisioningHelper.VersioningSettings.MajorAndMinor;

	private const string VersioningOnImagesProperty = "VersioningOnImages";

	internal const ProvisioningHelper.VersioningSettings DefaultVersioningOnImages = ProvisioningHelper.VersioningSettings.Major;

	private const ProvisioningHelper.VersioningSettings ComplexPublishingVersioningOnImages = ProvisioningHelper.VersioningSettings.MajorAndMinor;

	private const string VersioningOnReusableContentProperty = "VersioningOnReusableContent";

	internal const ProvisioningHelper.VersioningSettings DefaultVersioningOnReusableContent = ProvisioningHelper.VersioningSettings.Major;

	private const ProvisioningHelper.VersioningSettings ComplexPublishingVersioningOnReusableContent = ProvisioningHelper.VersioningSettings.Major;

	private const string EnableModerationOnDocumentsProperty = "EnableModerationOnDocuments";

	internal const bool DefaultEnableModerationOnDocuments = false;

	private const bool ComplexPublishingEnableModerationOnDocuments = true;

	private const string EnableModerationOnImagesProperty = "EnableModerationOnImages";

	internal const bool DefaultEnableModerationOnImages = false;

	private const bool ComplexPublishingEnableModerationOnImages = true;

	private const string EnableModerationOnReusableContentProperty = "EnableModerationOnReusableContent";

	internal const bool DefaultEnableModerationOnReusableContent = false;

	private const bool ComplexPublishingEnableModerationOnReusableContent = true;

	private const string EnableApprovalWorkflowOnDocumentsProperty = "EnableApprovalWorkflowOnDocuments";

	internal const bool DefaultEnableApprovalWorkflowOnDocuments = false;

	private const bool ComplexPublishingEnableApprovalWorkflowOnDocuments = true;

	private const string EnableApprovalWorkflowOnImagesProperty = "EnableApprovalWorkflowOnImages";

	internal const bool DefaultEnableApprovalWorkflowOnImages = false;

	private const bool ComplexPublishingEnableApprovalWorkflowOnImages = true;

	private const string RequireCheckoutOnDocumentsProperty = "RequireCheckoutOnDocuments";

	internal const bool DefaultRequireCheckoutOnDocuments = false;

	private const bool ComplexPublishingRequireCheckoutOnDocuments = true;

	private const string RequireCheckoutOnImagesProperty = "RequireCheckoutOnImages";

	internal const bool DefaultRequireCheckoutOnImages = false;

	private const bool ComplexPublishingRequireCheckoutOnImages = true;

	private const string EnableSchedulingOnDocumentsProperty = "EnableSchedulingOnDocuments";

	internal const bool DefaultEnableSchedulingOnDocuments = false;

	private const bool ComplexPublishingEnableSchedulingOnDocuments = true;

	private const string EnableSchedulingOnImagesProperty = "EnableSchedulingOnImages";

	internal const bool DefaultEnableSchedulingOnImages = false;

	private const bool ComplexPublishingEnableSchedulingOnImages = true;

	private const string ReusableContentExamples = "ReusableContentExamples";

	private const string DisableSaveSiteAsTemplate = "DisableSaveSiteAsTemplate";

	private const string VariationsInfrastructure = "VariationsInfrastructure";

	private const string AddSdpFeatures = "AddSdpFeatures";

	private const string ActivateSeoFeatureUpgradeAction = "ActivateSeoFeature";

	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		CommonUtilities.ConfirmNotNull(receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature, "receiverProperties.Feature");
		ULS.SendTraceTag(828860538u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Resources Feature activation event handled.");
		SPSite currentSite = default(SPSite);
		ref SPSite reference = ref currentSite;
		object parent = receiverProperties.Feature.Parent;
		reference = (SPSite)((parent is SPSite) ? parent : null);
		bool initialAllowAutoIndexing = currentSite.RootWeb.AllowAutomaticASPXPageIndexing;
		try
		{
			CmsSecurityUtilities.EnsureEvaluationNotExpired();
			CmsSecurityUtilities.RunWithWebCulture(currentSite.RootWeb, delegate
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_0021: Expected O, but got Unknown
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				CommonUtilities.ConfirmNotCentralAdminWebApp(currentSite.RootWeb);
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					try
					{
						if (currentSite.WebApplication.Features[FeatureIds.PublishingTimerJobs] == null)
						{
							ULS.SendTraceTag(1651193446u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Publishing Resources feature activation failed. Prerequisite web application feature Publishing Timer Jobs is not active.");
							throw new InvalidOperationException(Resources.GetFormattedString("NoWebAppFeatureForPublishingResources", Resources.GetBrandString("BaseWebApplicationFeatureTitle")));
						}
						ULS.SendTraceTag(1651193447u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Resources Feature verified prerequisite web application feature Publishing Timer Jobs is active.");
					}
					catch (UnauthorizedAccessException)
					{
						ULS.SendTraceTag(1651193448u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Publishing Resources Feature unable to verify prerequisite web application feature Publishing Timer Jobs is active.  The web application was inaccessible.");
					}
					ActivateCBSIfApplicable(currentSite);
					ActivateTaxonomyRefinementFeaturesIfApplicable(currentSite);
				});
				if (currentSite.Features[FeatureIds.PublishingPrerequisites] == null)
				{
					throw new SPException(Resources.GetString("NoPreReqFeatureForPublishingResources"));
				}
				ULS.SendTraceTag(892612966u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Calling RootProvisioner.Provision().");
				SPFeaturePropertyCollection properties = receiverProperties.Feature.Properties;
				SPFeatureProperty val = properties["AllowRss"];
				bool allowRss = val == null || Convert.ToBoolean(val.Value, CultureInfo.InvariantCulture);
				bool propertyValue = false;
				bool propertyValue2 = false;
				bool propertyValue3 = false;
				bool propertyValue4 = false;
				bool propertyValue5 = false;
				bool propertyValue6 = false;
				bool propertyValue7 = false;
				bool propertyValue8 = false;
				bool propertyValue9 = false;
				ProvisioningHelper.VersioningSettings propertyValue10 = ProvisioningHelper.VersioningSettings.Major;
				ProvisioningHelper.VersioningSettings propertyValue11 = ProvisioningHelper.VersioningSettings.Major;
				ProvisioningHelper.VersioningSettings propertyValue12 = ProvisioningHelper.VersioningSettings.Major;
				SPFeatureProperty val2 = properties["SimplePublishing"];
				if (val2 != null && !Convert.ToBoolean(val2.Value))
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
					propertyValue10 = ProvisioningHelper.VersioningSettings.MajorAndMinor;
					propertyValue11 = ProvisioningHelper.VersioningSettings.MajorAndMinor;
					propertyValue12 = ProvisioningHelper.VersioningSettings.Major;
				}
				SPFeatureProperty versioningFeatureParameter = ProvisioningHelper.GetVersioningFeatureParameter("VersioningOnDocuments", properties, ref propertyValue10, propertyValue10);
				SPFeatureProperty versioningFeatureParameter2 = ProvisioningHelper.GetVersioningFeatureParameter("VersioningOnImages", properties, ref propertyValue11, propertyValue11);
				ProvisioningHelper.GetVersioningFeatureParameter("VersioningOnReusableContent", properties, ref propertyValue12, propertyValue12);
				SPFeatureProperty boolFeatureParameter = ProvisioningHelper.GetBoolFeatureParameter("EnableModerationOnDocuments", properties, ref propertyValue, propertyValue);
				SPFeatureProperty boolFeatureParameter2 = ProvisioningHelper.GetBoolFeatureParameter("EnableModerationOnImages", properties, ref propertyValue2, propertyValue2);
				ProvisioningHelper.GetBoolFeatureParameter("EnableModerationOnReusableContent", properties, ref propertyValue3, propertyValue3);
				ProvisioningHelper.GetBoolFeatureParameter("EnableApprovalWorkflowOnDocuments", properties, ref propertyValue4, propertyValue4);
				ProvisioningHelper.GetBoolFeatureParameter("EnableApprovalWorkflowOnImages", properties, ref propertyValue5, propertyValue5);
				ProvisioningHelper.GetBoolFeatureParameter("RequireCheckoutOnDocuments", properties, ref propertyValue6, propertyValue6);
				ProvisioningHelper.GetBoolFeatureParameter("RequireCheckoutOnImages", properties, ref propertyValue7, propertyValue7);
				ProvisioningHelper.GetBoolFeatureParameter("EnableSchedulingOnDocuments", properties, ref propertyValue8, propertyValue8);
				ProvisioningHelper.GetBoolFeatureParameter("EnableSchedulingOnImages", properties, ref propertyValue9, propertyValue9);
				ProvisioningHelper.ValidateSchedulingParameterDependencies("SiteCollectionDocuments", propertyValue8, ref propertyValue, boolFeatureParameter, ref propertyValue10, versioningFeatureParameter);
				ProvisioningHelper.ValidateSchedulingParameterDependencies("SiteCollectionImages", propertyValue9, ref propertyValue2, boolFeatureParameter2, ref propertyValue11, versioningFeatureParameter2);
				RootProvisioner rootProvisioner = new RootProvisioner(currentSite, allowRss, propertyValue10, propertyValue11, propertyValue12, propertyValue, propertyValue2, propertyValue3, propertyValue4, propertyValue5, propertyValue6, propertyValue7, propertyValue8, propertyValue9, initialAllowAutoIndexing);
				rootProvisioner.Provision();
				ActivateSeoFeature(currentSite);
				ULS.SendTraceTag(892612967u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "RootProvisioner.Provision() completed successfully.");
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926248822u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Publishing Resources Feature activation failed. Exception: {0}.", ex.ToString());
			if (currentSite.RootWeb.AllowAutomaticASPXPageIndexing != initialAllowAutoIndexing)
			{
				try
				{
					currentSite.RootWeb.AllowAutomaticASPXPageIndexing = initialAllowAutoIndexing;
					currentSite.RootWeb.Update();
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(959723119u, ULSCat.msoulscat_CMS_Provisioning, ex2, string.Format(CultureInfo.InvariantCulture, "PublishingResourcesFeatureHandler.FeatureActivated: Failed to restore the AllowAutomaticASPXPageIndexing on root web {0} to {1}", new object[2]
					{
						currentSite.RootWeb.ServerRelativeUrl,
						initialAllowAutoIndexing.ToString(CultureInfo.InvariantCulture)
					}));
				}
			}
			throw;
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		ULS.SendTraceTag(828860721u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Resources Feature deactivation event handled.");
		try
		{
			object parent = properties.Feature.Parent;
			SPSite val = (SPSite)((parent is SPSite) ? parent : null);
			PublishingSiteFeatureHandler.ValidateThatPublishingFeatureIsOffOnAllWebs(val);
			ULS.SendTraceTag(892612968u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Calling RootProvisioner.Unprovision().");
			RootProvisioner rootProvisioner = new RootProvisioner(val, allowRss: true, ProvisioningHelper.VersioningSettings.Major, ProvisioningHelper.VersioningSettings.Major, ProvisioningHelper.VersioningSettings.Major, enableModerationOnDocuments: false, enableModerationOnImages: false, enableModerationOnReusableContent: false, enableApprovalWorkflowOnDocuments: false, enableApprovalWorkflowOnImages: false, requireCheckoutOnDocuments: false, requireCheckoutOnImages: false, enableSchedulingOnDocuments: false, enableSchedulingOnImages: false, val.RootWeb.AllowAutomaticASPXPageIndexing);
			rootProvisioner.Unprovision();
			DeactivateSeoFeature(val);
			ULS.SendTraceTag(892612969u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "RootProvisioner.Unprovision() completed successfully.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926248823u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Publishing Resources Feature DeActivation failed. Exception: {0}.", ex.ToString());
			throw;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(896219509u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Resources features installing.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(896219510u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Resources features uninstalling.");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		CommonUtilities.ConfirmNotNull(upgradeActionName, "upgradeActionName");
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			return;
		}
		SPWeb rootWeb = val.RootWeb;
		SPLog log = SPLog.GetInstance(typeof(PublishingFeatureHandler));
		switch (upgradeActionName)
		{
		case "DisableSaveSiteAsTemplate":
			if (ProvisioningHelper.DisableSaveSiteAsTemplateOnWeb(rootWeb))
			{
				rootWeb.Update();
			}
			break;
		case "ReusableContentExamples":
			CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, delegate
			{
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				SPList val2 = BaseUpgradeAction.TryGetListByUrl(log, rootWeb, "ReusableContent");
				SPContentType val3 = BaseUpgradeAction.TryGetContentType(log, rootWeb.AvailableContentTypes, ContentTypeId.ReusableHtml);
				SPContentType val4 = BaseUpgradeAction.TryGetContentType(log, rootWeb.AvailableContentTypes, ContentTypeId.ReusableText);
				SPField val5 = BaseUpgradeAction.TryGetField(log, rootWeb.AvailableFields, "ShowInRibbon");
				if (val2 != null && val3 != null && val4 != null && val5 != null)
				{
					if (!val2.Fields.ContainsField("ShowInRibbon"))
					{
						val2.Fields.Add(val5);
					}
					log.Info("Begin: Add Reusable Example to Reusable List.");
					try
					{
						RootProvisioner.CreateReusableContentExamples(val2);
					}
					catch (ArgumentException ex)
					{
						log.Warning("Error adding Reusable Example to Reusable List", (Exception)ex);
					}
					log.Info("End: Add Reusable Example to Reusable List.");
				}
				else
				{
					log.Warning("Missing Reusable Content Types, Skipping addition of reusable items");
				}
			});
			break;
		case "VariationsInfrastructure":
		{
			RelationshipsListUpgrader relationshipsListUpgrader = new RelationshipsListUpgrader(log);
			relationshipsListUpgrader.UpgradeRelationshipListV4(rootWeb);
			using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(val);
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(rootWeb);
			if (!publishingWeb.VariationLabelsListId.Equals(Guid.Empty))
			{
				SPList variationLabelsList = variationSettings.VariationLabelsList;
				if (variationLabelsList != null)
				{
					log.Info("Adding O15 fields to the variation labels list");
					if (RootProvisioner.UpgradeVariationLabelsList(variationLabelsList))
					{
						log.Info("Successfully added O15 fields to variation labels list.");
					}
					else
					{
						log.Info("Failed to add O15 fields to variation labels list. See ULS logs for details.");
					}
				}
				else
				{
					log.Info(string.Format(CultureInfo.InvariantCulture, "Failed to find a variations labels list in {0}", new object[1] { val.Url }));
				}
			}
			else
			{
				log.Info(string.Format(CultureInfo.InvariantCulture, "Failed to find a variations labels list ID in {0}", new object[1] { val.Url }));
			}
			break;
		}
		case "ActivateSeoFeature":
			ActivateSeoFeature(val);
			break;
		case "AddSdpFeatures":
			log.Info("Starting AddSdpFeatures");
			ActivateCBSIfApplicable(val);
			ActivateTaxonomyRefinementFeaturesIfApplicable(val);
			break;
		}
	}

	private static void ActivateSeoFeature(SPSite site)
	{
		if (site.CompatibilityLevel >= 15)
		{
			ULS.SendTraceTag(2371938u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Try activating SearchEngineOptimization Feature on Site at '{0}'.", site.Url);
			CommonUtilities.ActivateFeature(site.Features, FeatureIds.SearchEngineOptimization, "publishing");
			ULS.SendTraceTag(2371939u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "SearchEngineOptimization Feature activated on Site at '{0}'.", site.Url);
		}
		else
		{
			ULS.SendTraceTag(2371968u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "SearchEngineOptimization Feature not activated on Site at '{0}'. Site has compatibility level 14 or less.", site.Url);
		}
	}

	private static void DeactivateSeoFeature(SPSite site)
	{
		ULS.SendTraceTag(2371969u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Try deactivating SearchEngineOptimization Feature on Site at '{0}'.", site.Url);
		CommonUtilities.DeactivateFeature(site.Features, FeatureIds.SearchEngineOptimization, "publishing");
		ULS.SendTraceTag(2371970u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "SearchEngineOptimization Feature deactivated on Site at '{0}'.", site.Url);
	}

	private static void ActivateCBSIfApplicable(SPSite site)
	{
		ULS.SendTraceTag(1855558u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Try activating SearchDrivenContent Feature on Site at '{0}'.", site.Url);
		if (site != null && (SPPersistedObject)(object)site.WebApplication != (SPPersistedObject)null && (SPPersistedObject)(object)((SPPersistedObject)site.WebApplication).Farm != (SPPersistedObject)null && (SPPersistedObject)(object)((SPPersistedObject)site.WebApplication).Farm.FeatureDefinitions[SearchFeatureIds.SearchDrivenContent] != (SPPersistedObject)null && (SPPersistedObject)(object)((SPPersistedObject)site.WebApplication).Farm.FeatureDefinitions[WssFeatureIds.PremiumSite] != (SPPersistedObject)null && site.CompatibilityLevel > 14)
		{
			try
			{
				CommonUtilities.ActivateFeature(site.Features, SearchFeatureIds.SearchDrivenContent, "search");
				ULS.SendTraceTag(1855559u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "SearchDrivenContent Feature activated on Site at '{0}'.", site.Url);
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1855560u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "PublishingPrerequisites could not activate CBS.  Site {0}, Error was {1}.", site.ID, ex.Message);
				return;
			}
		}
		ULS.SendTraceTag(1855561u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "PublishingPrerequisites could not activate CBS. FeatureDefinition not on the farm.");
	}

	private static void ActivateTaxonomyRefinementFeaturesIfApplicable(SPSite site)
	{
		ULS.SendTraceTag(2454755u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Try activating TaxonomyRefinement Features on Site at '{0}'.", site.Url);
		IExpFeatureToggle expFeatureToggle = null;
		if (site != null && site.RootWeb != null && site.RootWeb.CurrentUser != null)
		{
			try
			{
				VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[1]
				{
					new KeyValuePair<string, string>("user", ((SPPrincipal)site.RootWeb.CurrentUser).LoginName)
				});
				expFeatureToggle = newSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.SearchPublicSitesFeatures, (KeyValuePair<string, string>[])null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3725085u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "ActivateTaxonomyRefinementFeaturesIfApplicable unable to get snapshot for current user. Exception: {0}", ex);
			}
		}
		if (expFeatureToggle == null)
		{
			ULS.SendTraceTag(3725086u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "TaxonomyRefinementFeatures won't activate because we can't get a snapshot for the current user.");
			return;
		}
		if (site != null && (SPPersistedObject)(object)site.WebApplication != (SPPersistedObject)null && (SPPersistedObject)(object)((SPPersistedObject)site.WebApplication).Farm != (SPPersistedObject)null && (SPPersistedObject)(object)((SPPersistedObject)site.WebApplication).Farm.FeatureDefinitions[SearchFeatureIds.SearchDrivenContent] != (SPPersistedObject)null && (SPPersistedObject)(object)((SPPersistedObject)site.WebApplication).Farm.FeatureDefinitions[WssFeatureIds.PremiumSite] != (SPPersistedObject)null && site.CompatibilityLevel >= 15 && expFeatureToggle.Enabled)
		{
			try
			{
				CommonUtilities.ActivateFeature(site.Features, FeatureIds.SearchTaxonomyRefinementWebParts, "search");
				ULS.SendTraceTag(2454784u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "SearchTaxonomyRefinementWebParts Feature activated on Site at '{0}'.", site.Url);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(2454785u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "PublishingPrerequisites could not activate SearchTaxonomyRefinementWebParts. Site {0}, Error was {1}.. Ex: {2}", site.ID, ex2.Message, ex2);
			}
			try
			{
				CommonUtilities.ActivateFeature(site.Features, FeatureIds.SearchTaxonomyRefinementWebPartsHtml, "search");
				ULS.SendTraceTag(2454786u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "SearchTaxonomyRefinementWebPartsHtml Feature activated on Site at '{0}'.", site.Url);
				return;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(2454787u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "PublishingPrerequisites could not activate SearchTaxonomyRefinementWebPartsHtml. Site {0}, Error was {1}. Ex: {2}", site.ID, ex3.Message, ex3);
				return;
			}
		}
		ULS.SendTraceTag(2454788u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "PublishingPrerequisites could not activate SearchTaxonomyRefinementWebParts and SearchTaxonomyRefinementWebPartsHtml. FeatureDefinition for dependent feature SearchDrivenContent not on the farm.");
	}
}
