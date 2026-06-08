using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class PublishingPrerequisitesFeatureHandler : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		CommonUtilities.ConfirmNotNull(receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature, "receiverProperties.Feature");
		ULS.SendTraceTag(946305395u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingPrerequisistes Feature activation event handled.");
		try
		{
			SPSite currentSite = default(SPSite);
			ref SPSite reference = ref currentSite;
			object parent = receiverProperties.Feature.Parent;
			reference = (SPSite)((parent is SPSite) ? parent : null);
			EnsureSitePagePublishingFeatureNotActivated(currentSite);
			CmsSecurityUtilities.RunWithWebCulture(currentSite.RootWeb, delegate
			{
				CommonUtilities.ConfirmNotCentralAdminWebApp(currentSite.RootWeb);
				ULS.SendTraceTag(946305396u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Calling EnablePublishingResourcesPrerequisistes() on site '{0}'.", currentSite.Url);
				ActivatePublishingResourcesPrerequisites(currentSite);
				ULS.SendTraceTag(946305397u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "EnablePublishingResourcesPrerequisistes() completed successfullyon site '{0}'.", currentSite.Url);
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946305398u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "PublishingPrerequisistes Feature activation failed. Exception: {0}.", ex.ToString());
			throw;
		}
	}

	private static void EnsureSitePagePublishingFeatureNotActivated(SPSite currentSite)
	{
		if (SPKillSwitch.IsActivated(new Guid("A948F2D4-28B0-4BE8-9218-6EDE474C3332"), "6/6/2017", "WEXSitePagePublishingNoLegacyPublishing") || currentSite.RootWeb.Features[Constants.SitePagePublishingFeatureId] == null)
		{
			return;
		}
		ULS.SendTraceTag(23356192u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "PublishingPrerequisistes Feature activation blocked by the SitePagePublishing feature being present in the root web");
		throw new NotSupportedException();
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(946305399u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingPrerequsisites Feature deactivation event handled.  The dependent WSS features are not deactivated since we don't know who else depends on them.");
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(946305400u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingPrerequisites features installing.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(946305401u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingPrerequisites features uninstalling.");
	}

	private static void ActivatePublishingResourcesPrerequisites(SPSite site)
	{
		ActivateRequiredWssSiteFeatures(site);
		ActivateRequiredWssWebFeatures(site.RootWeb);
	}

	private static void ActivateRequiredWssFeatures(SPFeatureCollection features, Guid[] requiredFeatureIds)
	{
		foreach (Guid featureId in requiredFeatureIds)
		{
			CommonUtilities.ActivateFeature(features, featureId, "WSS");
		}
	}

	private static void ActivateRequiredWssWebFeatures(SPWeb rootWeb)
	{
		try
		{
			ULS.SendTraceTag(946305586u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding ALL Required WSS Features on RootWeb at '{0}'.", rootWeb.Url);
			Guid[] requiredFeatureIds = new Guid[4]
			{
				WssFeatureIds.CustomList,
				WssFeatureIds.DocumentLibrary,
				WssFeatureIds.TasksList,
				WssFeatureIds.WorkflowHistoryList
			};
			ActivateRequiredWssFeatures(rootWeb.Features, requiredFeatureIds);
			ULS.SendTraceTag(946305587u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding ALL Required WSS Features on RootWeb at '{0}'.", rootWeb.Url);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946305588u, ULSCat.msoulscat_CMS_Provisioning, ex, "ActivateRequiredWssWebFeatures failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetString("ErrorProvisioningActivatingWssListFeatures"), ex);
		}
	}

	private static void ActivateRequiredWssSiteFeatures(SPSite site)
	{
		try
		{
			ULS.SendTraceTag(946305589u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding ALL Required WSS Features on Site Collection at '{0}'.", site.Url);
			Guid[] requiredFeatureIds = new Guid[1] { WssFeatureIds.BasicWebParts };
			ActivateRequiredWssFeatures(site.Features, requiredFeatureIds);
			ULS.SendTraceTag(946305590u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding ALL Required WSS Features on Site Collection at '{0}'.", site.Url);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946305591u, ULSCat.msoulscat_CMS_Provisioning, ex, "ActivateRequiredWssSiteFeatures failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetString("ErrorProvisioningActivatingWssSiteFeatures"), ex);
		}
	}
}
