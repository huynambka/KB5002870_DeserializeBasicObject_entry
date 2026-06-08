using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "9E132B04-191D-415F-9EEE-87BECC7CC9A0", IsBeta = true, Name = "AppTileProperties")]
[SubsetCallableType]
internal static class SPAppTileProperties
{
	private static readonly Guid MonitoredAppsUIFeatureGuid = new Guid("1b811cfe-8c78-4982-aad7-e5c112e397d1");

	[ClientCallable(IsBeta = true)]
	internal static SPAppProperties GetAppProperties(Guid appId, AppType appType, Guid productId, SPAppSource appSource, string assetId, string contentMarket, bool isTenantApp)
	{
		SPReliabilityMonitorBase.WriteUsageTag(17872522u, "Calling SPAppProperties.GetAppProperties");
		SPAppProperties sPAppProperties = new SPAppProperties();
		sPAppProperties.IsAnonymous = !SPUtilityInternal.IsUserAuthenticated;
		SPWeb web = SPContext.Current.Web;
		if (appId != Guid.Empty)
		{
			if (AppType.Tenant == appType || AppType.Instance == appType)
			{
				SPReliabilityMonitorBase.WriteUsageTag(17872523u, "GetAppProperties called for tenant app");
				SPAppInstance sPAppInstance = null;
				sPAppProperties.AppSettingsEnabled = SPAppAdministrationSecurityContext.CheckForInstallRights(web);
				if (!isTenantApp)
				{
					sPAppInstance = SPAppCatalog.GetAppInstance(web, appId);
					bool flag = SPAppAdministrationSecurityContext.CheckForInstallRights(web);
					sPAppProperties.RemoveEnabled = flag && SPAppUtils.GetUIStateWrapperFromInstance(sPAppInstance, web).UninstallEnabled;
					sPAppProperties.SideLoadEnabled = flag && appSource == SPAppSource.ObjectModel && sPAppInstance.Status == SPAppInstanceStatus.Installed;
					sPAppProperties.IsDisabled = sPAppInstance.Status == SPAppInstanceStatus.Disabled || sPAppInstance.Status == SPAppInstanceStatus.Disabling;
					if (productId != Guid.Empty && SPUtilityInternal.IsUserAuthenticated)
					{
						SPAppLicenseManager sPAppLicenseManager = new SPAppLicenseManager(web);
						SPAppLicenseCollection manageableAppLicensesForApp = sPAppLicenseManager.GetManageableAppLicensesForApp(forCurrentUser: true, productId, 1);
						sPAppProperties.ManageSeatsEnabled = manageableAppLicensesForApp.Count > 0;
					}
					else
					{
						sPAppProperties.ManageSeatsEnabled = false;
					}
					sPAppProperties.ManagePermissionsEnabled = web.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) && sPAppInstance.Status == SPAppInstanceStatus.Installed;
					sPAppProperties.MonitoringEnabled = IsFeatureEnabled(MonitoredAppsUIFeatureGuid) && web.DoesUserHavePermissions(SPBasePermissions.ViewUsageData);
					sPAppProperties.ManagedDeploymentEnabled = ManageDeploymentEnabled(appId, sPAppInstance, web);
				}
				SPAppMetadataDetail appDetails = null;
				try
				{
					switch (appSource)
					{
					case SPAppSource.Marketplace:
						OfficeProxy.GetAppDetails(null, contentMarket, assetId, out appDetails);
						break;
					case SPAppSource.CorporateCatalog:
					{
						using (SPTenantCorporateCatalogAccessor sPTenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(web))
						{
							if (sPTenantCorporateCatalogAccessor != null && productId != Guid.Empty)
							{
								appDetails = sPTenantCorporateCatalogAccessor.GetAppDetailsByProductID(productId);
							}
							if (appDetails == null)
							{
								ULS.SendTraceTag(17872524u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "viewlsts.aspx:  There was an error trying to get the app details for app with product id: {0} and app source: {1} in site with id:{2}.", productId, appSource, web.ID);
							}
						}
						break;
					}
					default:
					{
						if (SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog") || appSource != SPAppSource.SiteCollectionCorporateCatalog)
						{
							break;
						}
						using (SPSiteCollectionCorporateCatalogAccessor sPSiteCollectionCorporateCatalogAccessor = new SPSiteCollectionCorporateCatalogAccessor(web))
						{
							if (sPSiteCollectionCorporateCatalogAccessor != null && productId != Guid.Empty)
							{
								appDetails = sPSiteCollectionCorporateCatalogAccessor.GetAppDetailsByProductID(productId);
							}
							if (appDetails == null)
							{
								ULS.SendTraceTag(20726241u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "viewlsts.aspx:  There was an error trying to get the app details for app with product id: {0} and app source: {1} in site with id:{2}.", productId, appSource, web.ID);
							}
						}
						break;
					}
					}
				}
				catch (Exception ex)
				{
					if (SPUtility.FIsFatalException(ex))
					{
						throw;
					}
					ULS.SendTraceTag(17872525u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "viewlsts.aspx:  There was an error trying to get the app details for app with product id: {0} and app source: {1} in site with id:{2}." + ex.ToString(), productId, appSource, web.ID);
				}
				bool flag2 = SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled();
				if (appDetails != null)
				{
					if (appDetails.BasicDetails != null)
					{
						sPAppProperties.Publisher = appDetails.BasicDetails.Publisher;
						sPAppProperties.Description = appDetails.BasicDetails.ShortDescription;
						if (flag2 && appDetails.BasicDetails.IsClientSideSolution)
						{
							sPAppProperties.ManagePermissionsEnabled = false;
						}
					}
					if (!string.IsNullOrEmpty(appDetails.SupportUrl) && (appDetails.SupportUrl.StartsWith("http:", StringComparison.OrdinalIgnoreCase) || appDetails.SupportUrl.StartsWith("https:", StringComparison.OrdinalIgnoreCase)))
					{
						sPAppProperties.SupportUrl = appDetails.SupportUrl;
					}
					if (!string.IsNullOrEmpty(appDetails.eulaUrl) && (appDetails.eulaUrl.StartsWith("http:", StringComparison.OrdinalIgnoreCase) || appDetails.eulaUrl.StartsWith("https:", StringComparison.OrdinalIgnoreCase)))
					{
						sPAppProperties.EulaUrl = appDetails.eulaUrl;
					}
					sPAppProperties.ViewInMarketPlaceEnabled = true;
				}
			}
			else if (AppType.List == appType || appType == AppType.Doclib || AppType.CommonList == appType)
			{
				SPReliabilityMonitorBase.WriteUsageTag(17872526u, "SPAppProperties.GetAppProperties called for built-in app.");
				SPList sPList = web.Lists[appId];
				sPAppProperties.RemoveEnabled = sPList.AllowDeletion && sPList.DoesUserHavePermissions(SPBasePermissions.ManageLists);
				sPAppProperties.Publisher = "";
				sPAppProperties.Description = sPList.Description;
				if (sPList.ServerTemplate != null)
				{
					sPAppProperties.ViewInMarketPlaceEnabled = !sPList.ServerTemplate.Hidden;
				}
				sPAppProperties.ManagePermissionsEnabled = sPList.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
			}
			else if (AppType.Feature == appType)
			{
				SPReliabilityMonitorBase.WriteUsageTag(17872527u, "SPAppProperties.GetAppProperties called for feature as app.");
				SPFeature sPFeature = web.Features[appId];
				sPAppProperties.RemoveEnabled = web.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
				string description = "";
				try
				{
					CultureInfo culture = (sPFeature.Definition.SupportsLanguage(CultureInfo.CurrentUICulture) ? CultureInfo.CurrentUICulture : SPContext.Current.Web.LanguageCulture);
					description = sPFeature.Definition.GetDescription(culture);
				}
				catch (Exception ex2)
				{
					Guid guid = Guid.Empty;
					if (sPFeature.Definition != null)
					{
						guid = sPFeature.Definition.Id;
					}
					ULS.SendTraceTag(17872528u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "viewlsts.aspx:  There was an error trying to get the feature description for feature: {1} in site with id:{2}." + ex2.ToString(), guid, web.ID);
				}
				sPAppProperties.Publisher = "";
				sPAppProperties.Description = description;
			}
		}
		return sPAppProperties;
	}

	private static bool IsFeatureEnabled(Guid featureId)
	{
		return SPFarm.Local.FeatureDefinitions[featureId] != null;
	}

	private static bool ManageDeploymentEnabled(Guid appIdGuid, SPAppInstance appInstance, SPWeb web)
	{
		bool result = false;
		if (web.CurrentUser != null && web.CurrentUser.IsSiteAdmin)
		{
			if (appInstance == null)
			{
				appInstance = SPAppCatalog.GetAppInstance(web, appIdGuid);
			}
			result = appInstance.Status == SPAppInstanceStatus.Installed;
		}
		return result;
	}
}
