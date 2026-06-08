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

namespace Microsoft.SharePoint
{
	// Token: 0x02001282 RID: 4738
	[SubsetCallableType]
	[ClientCallableType(ServerTypeId = "9E132B04-191D-415F-9EEE-87BECC7CC9A0", IsBeta = true, Name = "AppTileProperties")]
	internal static class SPAppTileProperties
	{
		// Token: 0x0600BBF1 RID: 48113 RVA: 0x004C32FC File Offset: 0x004C14FC
		[ClientCallable(IsBeta = true)]
		internal static SPAppProperties GetAppProperties(Guid appId, Microsoft.SharePoint.AppType appType, Guid productId, SPAppSource appSource, string assetId, string contentMarket, bool isTenantApp)
		{
			SPReliabilityMonitorBase.WriteUsageTag(17872522U, "Calling SPAppProperties.GetAppProperties", null, default(Guid), null, null);
			SPAppProperties spappProperties = new SPAppProperties();
			spappProperties.IsAnonymous = !SPUtilityInternal.IsUserAuthenticated;
			SPWeb web = SPContext.Current.Web;
			if (appId != Guid.Empty)
			{
				if (Microsoft.SharePoint.AppType.Tenant == appType || Microsoft.SharePoint.AppType.Instance == appType)
				{
					SPReliabilityMonitorBase.WriteUsageTag(17872523U, "GetAppProperties called for tenant app", null, default(Guid), null, null);
					spappProperties.AppSettingsEnabled = SPAppAdministrationSecurityContext.CheckForInstallRights(web);
					if (!isTenantApp)
					{
						SPAppInstance appInstance = SPAppCatalog.GetAppInstance(web, appId);
						bool flag = SPAppAdministrationSecurityContext.CheckForInstallRights(web);
						spappProperties.RemoveEnabled = flag && SPAppUtils.GetUIStateWrapperFromInstance(appInstance, web).UninstallEnabled;
						spappProperties.SideLoadEnabled = flag && appSource == SPAppSource.ObjectModel && appInstance.Status == SPAppInstanceStatus.Installed;
						spappProperties.IsDisabled = appInstance.Status == SPAppInstanceStatus.Disabled || appInstance.Status == SPAppInstanceStatus.Disabling;
						if (productId != Guid.Empty && SPUtilityInternal.IsUserAuthenticated)
						{
							SPAppLicenseManager spappLicenseManager = new SPAppLicenseManager(web);
							SPAppLicenseCollection manageableAppLicensesForApp = spappLicenseManager.GetManageableAppLicensesForApp(true, productId, 1);
							spappProperties.ManageSeatsEnabled = manageableAppLicensesForApp.Count > 0;
						}
						else
						{
							spappProperties.ManageSeatsEnabled = false;
						}
						spappProperties.ManagePermissionsEnabled = web.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) && appInstance.Status == SPAppInstanceStatus.Installed;
						spappProperties.MonitoringEnabled = SPAppTileProperties.IsFeatureEnabled(SPAppTileProperties.MonitoredAppsUIFeatureGuid) && web.DoesUserHavePermissions(SPBasePermissions.ViewUsageData);
						spappProperties.ManagedDeploymentEnabled = SPAppTileProperties.ManageDeploymentEnabled(appId, appInstance, web);
					}
					SPAppMetadataDetail spappMetadataDetail = null;
					try
					{
						if (appSource == SPAppSource.Marketplace)
						{
							OfficeProxy.GetAppDetails(null, contentMarket, assetId, out spappMetadataDetail);
						}
						else
						{
							if (appSource == SPAppSource.CorporateCatalog)
							{
								using (SPTenantCorporateCatalogAccessor sptenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(web))
								{
									if (sptenantCorporateCatalogAccessor != null && productId != Guid.Empty)
									{
										spappMetadataDetail = sptenantCorporateCatalogAccessor.GetAppDetailsByProductID(productId);
									}
									if (spappMetadataDetail == null)
									{
										ULS.SendTraceTag(17872524U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "viewlsts.aspx:  There was an error trying to get the app details for app with product id: {0} and app source: {1} in site with id:{2}.", new object[] { productId, appSource, web.ID });
									}
									goto IL_029D;
								}
							}
							if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog") && appSource == SPAppSource.SiteCollectionCorporateCatalog)
							{
								using (SPSiteCollectionCorporateCatalogAccessor spsiteCollectionCorporateCatalogAccessor = new SPSiteCollectionCorporateCatalogAccessor(web))
								{
									if (spsiteCollectionCorporateCatalogAccessor != null && productId != Guid.Empty)
									{
										spappMetadataDetail = spsiteCollectionCorporateCatalogAccessor.GetAppDetailsByProductID(productId);
									}
									if (spappMetadataDetail == null)
									{
										ULS.SendTraceTag(20726241U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "viewlsts.aspx:  There was an error trying to get the app details for app with product id: {0} and app source: {1} in site with id:{2}.", new object[] { productId, appSource, web.ID });
									}
								}
							}
						}
						IL_029D:;
					}
					catch (Exception ex)
					{
						if (SPUtility.FIsFatalException(ex))
						{
							throw;
						}
						ULS.SendTraceTag(17872525U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "viewlsts.aspx:  There was an error trying to get the app details for app with product id: {0} and app source: {1} in site with id:{2}." + ex.ToString(), new object[] { productId, appSource, web.ID });
					}
					bool flag2 = SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled();
					if (spappMetadataDetail != null)
					{
						if (spappMetadataDetail.BasicDetails != null)
						{
							spappProperties.Publisher = spappMetadataDetail.BasicDetails.Publisher;
							spappProperties.Description = spappMetadataDetail.BasicDetails.ShortDescription;
							if (flag2 && spappMetadataDetail.BasicDetails.IsClientSideSolution)
							{
								spappProperties.ManagePermissionsEnabled = false;
							}
						}
						if (!string.IsNullOrEmpty(spappMetadataDetail.SupportUrl) && (spappMetadataDetail.SupportUrl.StartsWith("http:", StringComparison.OrdinalIgnoreCase) || spappMetadataDetail.SupportUrl.StartsWith("https:", StringComparison.OrdinalIgnoreCase)))
						{
							spappProperties.SupportUrl = spappMetadataDetail.SupportUrl;
						}
						if (!string.IsNullOrEmpty(spappMetadataDetail.eulaUrl) && (spappMetadataDetail.eulaUrl.StartsWith("http:", StringComparison.OrdinalIgnoreCase) || spappMetadataDetail.eulaUrl.StartsWith("https:", StringComparison.OrdinalIgnoreCase)))
						{
							spappProperties.EulaUrl = spappMetadataDetail.eulaUrl;
						}
						spappProperties.ViewInMarketPlaceEnabled = true;
					}
				}
				else if (Microsoft.SharePoint.AppType.List == appType || appType == Microsoft.SharePoint.AppType.Doclib || Microsoft.SharePoint.AppType.CommonList == appType)
				{
					SPReliabilityMonitorBase.WriteUsageTag(17872526U, "SPAppProperties.GetAppProperties called for built-in app.", null, default(Guid), null, null);
					SPList splist = web.Lists[appId];
					spappProperties.RemoveEnabled = splist.AllowDeletion && splist.DoesUserHavePermissions(SPBasePermissions.ManageLists);
					spappProperties.Publisher = "";
					spappProperties.Description = splist.Description;
					if (splist.ServerTemplate != null)
					{
						spappProperties.ViewInMarketPlaceEnabled = !splist.ServerTemplate.Hidden;
					}
					spappProperties.ManagePermissionsEnabled = splist.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
				}
				else if (Microsoft.SharePoint.AppType.Feature == appType)
				{
					SPReliabilityMonitorBase.WriteUsageTag(17872527U, "SPAppProperties.GetAppProperties called for feature as app.", null, default(Guid), null, null);
					SPFeature spfeature = web.Features[appId];
					spappProperties.RemoveEnabled = web.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
					string text = "";
					try
					{
						CultureInfo cultureInfo = (spfeature.Definition.SupportsLanguage(CultureInfo.CurrentUICulture) ? CultureInfo.CurrentUICulture : SPContext.Current.Web.LanguageCulture);
						text = spfeature.Definition.GetDescription(cultureInfo);
					}
					catch (Exception ex2)
					{
						Guid guid = Guid.Empty;
						if (spfeature.Definition != null)
						{
							guid = spfeature.Definition.Id;
						}
						ULS.SendTraceTag(17872528U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "viewlsts.aspx:  There was an error trying to get the feature description for feature: {1} in site with id:{2}." + ex2.ToString(), new object[] { guid, web.ID });
					}
					spappProperties.Publisher = "";
					spappProperties.Description = text;
				}
			}
			return spappProperties;
		}

		// Token: 0x0600BBF2 RID: 48114 RVA: 0x004C3900 File Offset: 0x004C1B00
		private static bool IsFeatureEnabled(Guid featureId)
		{
			return SPFarm.Local.FeatureDefinitions[featureId] != null;
		}

		// Token: 0x0600BBF3 RID: 48115 RVA: 0x004C3918 File Offset: 0x004C1B18
		private static bool ManageDeploymentEnabled(Guid appIdGuid, SPAppInstance appInstance, SPWeb web)
		{
			bool flag = false;
			if (web.CurrentUser != null && web.CurrentUser.IsSiteAdmin)
			{
				if (appInstance == null)
				{
					appInstance = SPAppCatalog.GetAppInstance(web, appIdGuid);
				}
				flag = appInstance.Status == SPAppInstanceStatus.Installed;
			}
			return flag;
		}

		// Token: 0x04006EAF RID: 28335
		private static readonly Guid MonitoredAppsUIFeatureGuid = new Guid("1b811cfe-8c78-4982-aad7-e5c112e397d1");
	}
}
