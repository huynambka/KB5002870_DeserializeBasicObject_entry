using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Marketplace;

internal class SPMarketplaceSettings : IDisposable
{
	private const string AppPurchaseEnabledPropertyName = "__AppPurchaseEnabled";

	private Guid hostSiteId = Guid.Empty;

	private bool? canPurchaseApps = null;

	private SPResourcePath appRequestsListFullPath;

	private SPSite site;

	internal bool HostSiteExist => hostSiteId != Guid.Empty;

	internal SPResourcePath AppRequestsListFullPath
	{
		get
		{
			if (SPResourcePath.IsNullOrEmpty(appRequestsListFullPath) && HostSiteExist)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					SPList listByTemplateFeatureId = SPCorporateCuratedGalleryHelper.GetListByTemplateFeatureId(site.RootWeb, "334DFC83-8655-48A1-B79D-68B7F6C63222");
					if (listByTemplateFeatureId != null)
					{
						appRequestsListFullPath = site.MakeFullUrl(listByTemplateFeatureId.RootFolder.ServerRelativePath);
					}
				});
			}
			return appRequestsListFullPath;
		}
	}

	internal bool CanPurchaseApps
	{
		get
		{
			if (!canPurchaseApps.HasValue)
			{
				if (HostSiteExist)
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						string value = site.RootWeb.Properties["__AppPurchaseEnabled"];
						if (!bool.TryParse(value, out var result))
						{
							canPurchaseApps = true;
						}
						else
						{
							canPurchaseApps = result;
						}
					});
				}
				else
				{
					canPurchaseApps = true;
				}
			}
			return canPurchaseApps.Value;
		}
	}

	internal SPMarketplaceSettings(SPWeb clientWeb)
		: this(SPCorporateCuratedGallerySettingsFactory.GetSettings(clientWeb))
	{
	}

	internal SPMarketplaceSettings(SPWebApplication webApp)
		: this(new SPCorporateCuratedGallerySettings(webApp))
	{
	}

	internal SPMarketplaceSettings(SPCorporateCuratedGallerySettingsBase corporateCuratedGallerySettings)
	{
		SPMarketplaceSettings sPMarketplaceSettings = this;
		if (!(corporateCuratedGallerySettings.HostSiteId != Guid.Empty))
		{
			return;
		}
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			try
			{
				sPMarketplaceSettings.site = new SPSite(corporateCuratedGallerySettings.HostSiteId);
				if (sPMarketplaceSettings.site != null && sPMarketplaceSettings.site.RootWeb != null)
				{
					sPMarketplaceSettings.hostSiteId = sPMarketplaceSettings.site.ID;
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(2488095u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Cannot find app catalog site with Id {0}.", corporateCuratedGallerySettings.HostSiteId);
				sPMarketplaceSettings.hostSiteId = Guid.Empty;
			}
		});
	}

	public void Dispose()
	{
		if (site != null)
		{
			site.Dispose();
			site = null;
		}
	}

	internal static void CheckMarketplaceConnection()
	{
		if (!IsMarketplaceConnectionEnabled())
		{
			ULS.SendTraceTag(1980547u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Public app marketplace is disabled for this farm.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "MarketplaceSettingsException_MarketplaceDisabled"));
		}
	}

	internal static string GetUniqueCatalogId(SPSite site)
	{
		SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(site);
		return settings.GetStringProperty("__MarketplaceUniqueCatId");
	}

	internal static void SetUniqueCatalogId(SPSite site, string uniqueCatalogId)
	{
		SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(site);
		settings.SetProperty("__MarketplaceUniqueCatId", uniqueCatalogId);
	}

	internal static bool IsAppAcquisitionEnabled(SPWeb web)
	{
		SPMarketplaceSettings sPMarketplaceSettings = new SPMarketplaceSettings(web);
		return sPMarketplaceSettings.CanPurchaseApps;
	}

	internal static bool IsAppAcquisitionEnabled(SPWebApplication webApplication)
	{
		SPMarketplaceSettings sPMarketplaceSettings = new SPMarketplaceSettings(webApplication);
		return sPMarketplaceSettings.CanPurchaseApps;
	}

	internal static bool IsAppAcquisitionEnabled(SPSiteSubscription siteSubscription)
	{
		SPMarketplaceSettings sPMarketplaceSettings = new SPMarketplaceSettings(new SPTenantCorporateCuratedGallerySettings(siteSubscription));
		return sPMarketplaceSettings.CanPurchaseApps;
	}

	internal static bool IsMarketplaceConnectionEnabled()
	{
		OfficeProxySettings officeProxySettings = OfficeProxySettings.GetOfficeProxySettings();
		if (officeProxySettings != null && !officeProxySettings.MarketplaceConnectionEnabled)
		{
			return false;
		}
		return true;
	}

	internal static void SetMarketplaceConnectionSettings(bool enable)
	{
		OfficeProxySettings officeProxySettings = OfficeProxySettings.GetOfficeProxySettings(useInitializationSettings: false);
		if (officeProxySettings == null)
		{
			officeProxySettings = new OfficeProxySettings();
		}
		officeProxySettings.MarketplaceConnectionEnabled = enable;
		OfficeProxySettings.PersistOfficeProxySettings(officeProxySettings);
	}

	internal void SetAppAcquisitionFlag(bool enable)
	{
		if (enable == CanPurchaseApps)
		{
			return;
		}
		if (!enable && !HostSiteExist)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "MarketplaceSettings_MissingCorporateCatalogSite"));
		}
		using SPWeb sPWeb = site.OpenWeb();
		try
		{
			if (!enable)
			{
				ConfigAppRequestsList(sPWeb);
			}
			sPWeb.Properties["__AppPurchaseEnabled"] = enable.ToString();
			sPWeb.Properties.Update();
			SendAppPurchaseDataPointValue(enable, sPWeb.Site.SiteSubscription != null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1980548u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Cannot {0} app acquisition. Error: {1}", enable ? "enable" : "disable", ex);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequests_UpdateAppAcquisitionSettingFailed", enable), ex);
		}
	}

	internal static void SendAppPurchaseDataPointValue(bool enablePurchase, bool isTenantScoped)
	{
		if (enablePurchase)
		{
			if (isTenantScoped)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_APPSTOREPURCHASESENABLEDONTENANTCOUNT);
			}
			else
			{
				SQM.DpIncrementOne(SQMDP.DATAID_APPSTOREPURCHASESENABLEDONWEBAPPCOUNT);
			}
		}
		else if (isTenantScoped)
		{
			SQM.DpIncrementOne(SQMDP.DATAID_APPSTOREPURCHASESDISABLEDONTENANTCOUNT);
		}
		else
		{
			SQM.DpIncrementOne(SQMDP.DATAID_APPSTOREPURCHASESDISABLEDONWEBAPPCOUNT);
		}
	}

	private void ConfigAppRequestsList(SPWeb web)
	{
		Guid featureId = new Guid("334DFC83-8655-48A1-B79D-68B7F6C63222");
		if (AppRequestsListFullPath == null)
		{
			if (web.Features[featureId] != null)
			{
				web.Features.Remove(featureId);
			}
			web.Features.Add(featureId);
		}
	}
}
