using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200107D RID: 4221
	internal static class SPClientSideFrameworkFlights
	{
		// Token: 0x0600AABA RID: 43706 RVA: 0x0044A056 File Offset: 0x00448256
		internal static bool IsClientSideAllFlightsEnabled()
		{
			return SPClientSideFrameworkFlights.ClientSideFrameworkServerDebugFlagEnabled || (SPClientSideFrameworkFlights.IsClientSidePackageDeploymentEnabled() && SPClientSideFrameworkFlights.IsWebPartsOnClassicPageEnabled() && SPClientSideFrameworkFlights.IsApplicationsAndWebPartsEnabled() && SPClientSideFrameworkFlights.IsFlightEnabled(ExpFeatureId.SppplatClientSideFrameworkFeature, null)) || SPClientSideFrameworkFlights.IsTenantDevSite();
		}

		// Token: 0x0600AABB RID: 43707 RVA: 0x0044A088 File Offset: 0x00448288
		internal static bool IsApplicationsAndWebPartsEnabled()
		{
			return SPClientSideFrameworkFlights.ClientSideFrameworkServerDebugFlagEnabled || (SPClientSideFrameworkFlights.IsClientSidePackageDeploymentEnabled() && SPClientSideFrameworkFlights.IsWebPartsOnClassicPageEnabled() && SPClientSideFrameworkFlights.IsFlightEnabled(ExpFeatureId.SppplatApplicationsAndWebPartsFeature, null)) || SPClientSideFrameworkFlights.IsTenantDevSite();
		}

		// Token: 0x0600AABC RID: 43708 RVA: 0x0044A0B3 File Offset: 0x004482B3
		internal static bool IsWebPartsOnClassicPageEnabled()
		{
			return SPClientSideFrameworkFlights.ClientSideFrameworkServerDebugFlagEnabled || (SPClientSideFrameworkFlights.IsClientSidePackageDeploymentEnabled() && SPClientSideFrameworkFlights.IsFlightEnabled(ExpFeatureId.CSWPOnClassicPages, null)) || SPClientSideFrameworkFlights.IsTenantDevSite();
		}

		// Token: 0x0600AABD RID: 43709 RVA: 0x0044A0D7 File Offset: 0x004482D7
		internal static bool IsClientSidePackageDeploymentEnabled()
		{
			return SPClientSideFrameworkFlights.ClientSideFrameworkServerDebugFlagEnabled || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPPLATPackagingDeployment) || SPClientSideFrameworkFlights.IsTenantDevSite();
		}

		// Token: 0x0600AABE RID: 43710 RVA: 0x0044A0F3 File Offset: 0x004482F3
		internal static bool IsClientSidePackageDeploymentEnabled(SPSiteSubscription subscription)
		{
			return SPClientSideFrameworkFlights.ClientSideFrameworkServerDebugFlagEnabled || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPPLATPackagingDeployment) || SPClientSideFrameworkFlights.IsTenantDevSite(subscription);
		}

		// Token: 0x0600AABF RID: 43711 RVA: 0x0044A110 File Offset: 0x00448310
		internal static bool IsClientSideThirdPartyPackageDeploymentEnabled()
		{
			bool flag = SPClientSideFrameworkFlights.ClientSideFrameworkServerDebugFlagEnabled;
			if (!flag)
			{
				if (SPContext.Current != null)
				{
					flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPPPLATPackagingDeploymentTenantScoped);
					if (!flag)
					{
						flag = SPClientSideFrameworkFlights.IsTenantDevSite(SPContext.Current.SiteSubscription);
					}
				}
				else
				{
					flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPPLATThirdPartyPackagingDeployment);
				}
			}
			return flag;
		}

		// Token: 0x0600AAC0 RID: 43712 RVA: 0x0044A160 File Offset: 0x00448360
		internal static bool IsSiteCollectionAppCatalogFlightEnabled(SPSite site, out string reason)
		{
			reason = string.Empty;
			if (SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "3/20/2017", "Enable site collection app catalog"))
			{
				reason = SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogNotReleased", new object[0]);
				return false;
			}
			if (!SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled(site.SiteSubscription, site.RootWeb))
			{
				reason = SPResource.GetString("ClientSideApplication_SPFXNotReleased", new object[0]);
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
				reason = SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogNotReleased", new object[0]);
				return false;
			}
			return true;
		}

		// Token: 0x0600AAC1 RID: 43713 RVA: 0x0044A214 File Offset: 0x00448414
		internal static bool IsClientSideThirdPartyPackageDeploymentEnabled(SPSiteSubscription subscription, SPWeb web)
		{
			bool flag = SPClientSideFrameworkFlights.ClientSideFrameworkServerDebugFlagEnabled;
			if (!flag)
			{
				if (subscription != null)
				{
					flag = SPClientSideFrameworkFlights.IsFlightEnabled(ExpFeatureId.SPPPLATPackagingDeploymentTenantScoped, subscription);
				}
				else
				{
					flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPPLATThirdPartyPackagingDeployment);
				}
				if (!flag)
				{
					flag = SPClientSideFrameworkFlights.IsTenantDevSite(subscription);
				}
				if (!flag && web != null && web.SiteSubscriptionSettingsCache != null)
				{
					flag = web.SiteSubscriptionSettingsCache.ReleaseTrack == SPTenantAdmin.ReleaseTrack.FirstRelease;
				}
			}
			return flag;
		}

		// Token: 0x0600AAC2 RID: 43714 RVA: 0x0044A270 File Offset: 0x00448470
		internal static bool IsClientSideExtensionsEnabled(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			bool flag = SPClientSideFrameworkFlights.IsFlightEnabled(ExpFeatureId.FieldCustomizerInListNext, web.Site.SiteSubscription) || SPClientSideFrameworkFlights.IsFlightEnabled(ExpFeatureId.CustomActionsInListNext, web.Site.SiteSubscription) || SPClientSideFrameworkFlights.IsFlightEnabled(ExpFeatureId.CustomActionsInModernPage, web.Site.SiteSubscription) || SPClientSideFrameworkFlights.IsTenantDevSite(web.Site.SiteSubscription);
			if (!flag && web.SiteSubscriptionSettingsCache != null)
			{
				flag = !SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ExtensionsDisabledKillSwitch, "9/11/2017", "Enable client side extensions for First Release tenants") && web.SiteSubscriptionSettingsCache.ReleaseTrack == SPTenantAdmin.ReleaseTrack.FirstRelease;
			}
			return flag;
		}

		// Token: 0x0600AAC3 RID: 43715 RVA: 0x0044A318 File Offset: 0x00448518
		internal static bool IsPublicCdnClientSideRuntimeEnabled()
		{
			return SPClientSideFrameworkFlights.ClientSideFrameworkServerDebugFlagEnabled || (SPClientSideFrameworkFlights.IsFlightEnabled(ExpFeatureId.WexPublishingPublicCdn, null) && SPClientSideFrameworkFlights.IsFlightEnabled(ExpFeatureId.WexPublishingPublicCdnClientSideRuntime, null));
		}

		// Token: 0x0600AAC4 RID: 43716 RVA: 0x0044A33D File Offset: 0x0044853D
		internal static bool IsCustomActionsInModernPageEnabled()
		{
			return !SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideExtensionTenantCheckKillSwitch, "05/17/2017", "Enable client side extensions via dev tenant") && ((SPContext.Current != null && SPClientSideFrameworkFlights.IsFlightEnabled(ExpFeatureId.CustomActionsInModernPage, SPContext.Current.SiteSubscription)) || SPClientSideFrameworkFlights.IsTenantDevSite());
		}

		// Token: 0x0600AAC5 RID: 43717 RVA: 0x0044A37B File Offset: 0x0044857B
		internal static bool IsDebuggingEnabled()
		{
			return SPClientSideFrameworkFlights.ClientSideFrameworkServerDebugFlagEnabled || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatDevCookiesEnabled) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatSpfxDebugEnabled);
		}

		// Token: 0x0600AAC6 RID: 43718 RVA: 0x0044A3A8 File Offset: 0x004485A8
		private static bool IsFlightEnabled(ExpFeatureId featureId, SPSiteSubscription subscription)
		{
			if (subscription != null)
			{
				Guid guid = Guid.Empty;
				if (subscription != null)
				{
					guid = subscription.Id.Id;
				}
				return DarkDeploymentUtility.IsFeatureEnabled(featureId, null, guid);
			}
			if (!SPContext.IsCurrentContextInitialized)
			{
				SPUserEngagement.WriteDiagnosticEvent("ClientSideFramework_SPContextNotInitialized", null);
				return DarkDeploymentUtility.IsFeatureEnabled(featureId, null, Guid.Empty);
			}
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, featureId);
		}

		// Token: 0x0600AAC7 RID: 43719 RVA: 0x0044A400 File Offset: 0x00448600
		internal static bool IsWebApiPermissionRequestsFlightEnabled(SPSite site)
		{
			if (!SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled(site.SiteSubscription, site.RootWeb))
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
				ULS.SendTraceTag(25216648U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "WebApiPermissionRequests feature is not enabled");
			}
			return flag;
		}

		// Token: 0x170033DB RID: 13275
		// (get) Token: 0x0600AAC8 RID: 43720 RVA: 0x0044A49D File Offset: 0x0044869D
		private static bool ClientSideFrameworkServerDebugFlagEnabled
		{
			get
			{
				return SPFarm.CheckFlag(ServerDebugFlags.EnableClientSideFramework);
			}
		}

		// Token: 0x0600AAC9 RID: 43721 RVA: 0x0044A4A9 File Offset: 0x004486A9
		internal static bool IsTenantDevSite()
		{
			return false;
		}

		// Token: 0x0600AACA RID: 43722 RVA: 0x0044A4AC File Offset: 0x004486AC
		internal static bool IsTenantDevSite(SPSiteSubscription subscription)
		{
			return false;
		}

		// Token: 0x040061DA RID: 25050
		private static readonly Guid ExtensionsDisabledKillSwitch = new Guid("{6F286A42-362C-4E7A-87D7-781E8174D504}");

		// Token: 0x040061DB RID: 25051
		private static readonly Guid UseCacheDevSiteKillSwitch = new Guid("{D8964EE1-D6A2-4B84-9B0F-35598DB7FFB2}");

		// Token: 0x040061DC RID: 25052
		internal static readonly Guid ClientSideExtensionTenantCheckKillSwitch = new Guid("{2205F4AA-F1CA-4B0D-8B29-5F2519606D49}");

		// Token: 0x040061DD RID: 25053
		internal static readonly Guid DeployEverywhereKillSwitch = new Guid("{2FB0E316-E457-4979-B6AB-AC718BBE6BF3}");

		// Token: 0x040061DE RID: 25054
		internal static readonly Guid EnforceUniquePackagesKillSwitch = new Guid("{DE322E05-D7E1-42BC-AC05-31E119B56DEB}");

		// Token: 0x040061DF RID: 25055
		internal static readonly Guid ClientSideAssetUploadKillSwitch = new Guid("{999FAEA3-F8C9-4E54-A77C-9C4FAF28264F}");

		// Token: 0x040061E0 RID: 25056
		internal static readonly Guid ClientSideManifestCacheManagementRefactorKillSwitch = new Guid("{26EDEF28-1EC5-446d-80E2-D13A7AAC5D61}");
	}
}
