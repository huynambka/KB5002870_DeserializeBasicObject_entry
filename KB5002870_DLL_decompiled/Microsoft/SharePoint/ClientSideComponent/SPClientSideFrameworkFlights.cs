using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

namespace Microsoft.SharePoint.ClientSideComponent;

internal static class SPClientSideFrameworkFlights
{
	private static readonly Guid ExtensionsDisabledKillSwitch = new Guid("{6F286A42-362C-4E7A-87D7-781E8174D504}");

	private static readonly Guid UseCacheDevSiteKillSwitch = new Guid("{D8964EE1-D6A2-4B84-9B0F-35598DB7FFB2}");

	internal static readonly Guid ClientSideExtensionTenantCheckKillSwitch = new Guid("{2205F4AA-F1CA-4B0D-8B29-5F2519606D49}");

	internal static readonly Guid DeployEverywhereKillSwitch = new Guid("{2FB0E316-E457-4979-B6AB-AC718BBE6BF3}");

	internal static readonly Guid EnforceUniquePackagesKillSwitch = new Guid("{DE322E05-D7E1-42BC-AC05-31E119B56DEB}");

	internal static readonly Guid ClientSideAssetUploadKillSwitch = new Guid("{999FAEA3-F8C9-4E54-A77C-9C4FAF28264F}");

	internal static readonly Guid ClientSideManifestCacheManagementRefactorKillSwitch = new Guid("{26EDEF28-1EC5-446d-80E2-D13A7AAC5D61}");

	private static bool ClientSideFrameworkServerDebugFlagEnabled => SPFarm.CheckFlag((ServerDebugFlags)50005);

	internal static bool IsClientSideAllFlightsEnabled()
	{
		if (!ClientSideFrameworkServerDebugFlagEnabled && (!IsClientSidePackageDeploymentEnabled() || !IsWebPartsOnClassicPageEnabled() || !IsApplicationsAndWebPartsEnabled() || !IsFlightEnabled(ExpFeatureId.SppplatClientSideFrameworkFeature, null)))
		{
			return IsTenantDevSite();
		}
		return true;
	}

	internal static bool IsApplicationsAndWebPartsEnabled()
	{
		if (!ClientSideFrameworkServerDebugFlagEnabled && (!IsClientSidePackageDeploymentEnabled() || !IsWebPartsOnClassicPageEnabled() || !IsFlightEnabled(ExpFeatureId.SppplatApplicationsAndWebPartsFeature, null)))
		{
			return IsTenantDevSite();
		}
		return true;
	}

	internal static bool IsWebPartsOnClassicPageEnabled()
	{
		if (!ClientSideFrameworkServerDebugFlagEnabled && (!IsClientSidePackageDeploymentEnabled() || !IsFlightEnabled(ExpFeatureId.CSWPOnClassicPages, null)))
		{
			return IsTenantDevSite();
		}
		return true;
	}

	internal static bool IsClientSidePackageDeploymentEnabled()
	{
		if (!ClientSideFrameworkServerDebugFlagEnabled && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPPLATPackagingDeployment))
		{
			return IsTenantDevSite();
		}
		return true;
	}

	internal static bool IsClientSidePackageDeploymentEnabled(SPSiteSubscription subscription)
	{
		if (!ClientSideFrameworkServerDebugFlagEnabled && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPPLATPackagingDeployment))
		{
			return IsTenantDevSite(subscription);
		}
		return true;
	}

	internal static bool IsClientSideThirdPartyPackageDeploymentEnabled()
	{
		bool flag = ClientSideFrameworkServerDebugFlagEnabled;
		if (!flag)
		{
			if (SPContext.Current != null)
			{
				flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPPPLATPackagingDeploymentTenantScoped);
				if (!flag)
				{
					flag = IsTenantDevSite(SPContext.Current.SiteSubscription);
				}
			}
			else
			{
				flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPPLATThirdPartyPackagingDeployment);
			}
		}
		return flag;
	}

	internal static bool IsSiteCollectionAppCatalogFlightEnabled(SPSite site, out string reason)
	{
		reason = string.Empty;
		if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "3/20/2017", "Enable site collection app catalog"))
		{
			if (!IsClientSideThirdPartyPackageDeploymentEnabled(site.SiteSubscription, site.RootWeb))
			{
				reason = SPResource.GetString("ClientSideApplication_SPFXNotReleased");
				return false;
			}
			bool flag = false;
			if (SPContext.IsCurrentContextInitialized)
			{
				flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatSiteCollectionAppCatalog);
			}
			else if (site.SiteSubscription != null)
			{
				flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SppplatSiteCollectionAppCatalog, null, site.SafeSubScriptionId);
			}
			if (!flag)
			{
				reason = SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogNotReleased");
				return false;
			}
			return true;
		}
		reason = SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogNotReleased");
		return false;
	}

	internal static bool IsClientSideThirdPartyPackageDeploymentEnabled(SPSiteSubscription subscription, SPWeb web)
	{
		bool flag = ClientSideFrameworkServerDebugFlagEnabled;
		if (!flag)
		{
			flag = ((subscription == null) ? VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPPLATThirdPartyPackagingDeployment) : IsFlightEnabled(ExpFeatureId.SPPPLATPackagingDeploymentTenantScoped, subscription));
			if (!flag)
			{
				flag = IsTenantDevSite(subscription);
			}
			if (!flag && web != null && web.SiteSubscriptionSettingsCache != null)
			{
				flag = web.SiteSubscriptionSettingsCache.ReleaseTrack == SPTenantAdmin.ReleaseTrack.FirstRelease;
			}
		}
		return flag;
	}

	internal static bool IsClientSideExtensionsEnabled(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		bool flag = IsFlightEnabled(ExpFeatureId.FieldCustomizerInListNext, web.Site.SiteSubscription) || IsFlightEnabled(ExpFeatureId.CustomActionsInListNext, web.Site.SiteSubscription) || IsFlightEnabled(ExpFeatureId.CustomActionsInModernPage, web.Site.SiteSubscription) || IsTenantDevSite(web.Site.SiteSubscription);
		if (!flag && web.SiteSubscriptionSettingsCache != null)
		{
			flag = !SPKillSwitch.IsActivated(ExtensionsDisabledKillSwitch, "9/11/2017", "Enable client side extensions for First Release tenants") && web.SiteSubscriptionSettingsCache.ReleaseTrack == SPTenantAdmin.ReleaseTrack.FirstRelease;
		}
		return flag;
	}

	internal static bool IsPublicCdnClientSideRuntimeEnabled()
	{
		if (!ClientSideFrameworkServerDebugFlagEnabled)
		{
			if (IsFlightEnabled(ExpFeatureId.WexPublishingPublicCdn, null))
			{
				return IsFlightEnabled(ExpFeatureId.WexPublishingPublicCdnClientSideRuntime, null);
			}
			return false;
		}
		return true;
	}

	internal static bool IsCustomActionsInModernPageEnabled()
	{
		if (!SPKillSwitch.IsActivated(ClientSideExtensionTenantCheckKillSwitch, "05/17/2017", "Enable client side extensions via dev tenant"))
		{
			if (SPContext.Current == null || !IsFlightEnabled(ExpFeatureId.CustomActionsInModernPage, SPContext.Current.SiteSubscription))
			{
				return IsTenantDevSite();
			}
			return true;
		}
		return false;
	}

	internal static bool IsDebuggingEnabled()
	{
		if (!ClientSideFrameworkServerDebugFlagEnabled && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatDevCookiesEnabled))
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatSpfxDebugEnabled);
		}
		return true;
	}

	private static bool IsFlightEnabled(ExpFeatureId featureId, SPSiteSubscription subscription)
	{
		if (subscription == null)
		{
			if (!SPContext.IsCurrentContextInitialized)
			{
				SPUserEngagement.WriteDiagnosticEvent("ClientSideFramework_SPContextNotInitialized");
				return DarkDeploymentUtility.IsFeatureEnabled(featureId, null, Guid.Empty);
			}
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, featureId);
		}
		Guid tenantId = Guid.Empty;
		if (subscription != null)
		{
			tenantId = subscription.Id.Id;
		}
		return DarkDeploymentUtility.IsFeatureEnabled(featureId, null, tenantId);
	}

	internal static bool IsWebApiPermissionRequestsFlightEnabled(SPSite site)
	{
		if (!IsClientSideThirdPartyPackageDeploymentEnabled(site.SiteSubscription, site.RootWeb))
		{
			return false;
		}
		bool flag = false;
		if (SPContext.IsCurrentContextInitialized)
		{
			flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableWebApiPermissionRequests);
		}
		else if (site.SiteSubscription != null)
		{
			flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EnableWebApiPermissionRequests, null, site.SafeSubScriptionId);
		}
		if (!flag && site.RootWeb != null && site.RootWeb.SiteSubscriptionSettingsCache != null)
		{
			flag = site.RootWeb.SiteSubscriptionSettingsCache.ReleaseTrack == SPTenantAdmin.ReleaseTrack.FirstRelease;
		}
		if (!flag)
		{
			ULS.SendTraceTag(25216648u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "WebApiPermissionRequests feature is not enabled");
		}
		return flag;
	}

	internal static bool IsTenantDevSite()
	{
		return false;
	}

	internal static bool IsTenantDevSite(SPSiteSubscription subscription)
	{
		return false;
	}
}
