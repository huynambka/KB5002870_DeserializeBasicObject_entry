using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal abstract class SPCorporateCuratedGallerySettingsBase
{
	private Guid hostSiteId;

	private Guid corporateCatalogId;

	private Uri hostSiteUrl;

	private Uri hostSiteFullUrl;

	private Uri corporateCatalogUrl;

	private bool useSPSiteAdministration;

	private SPUrlZone urlZone;

	protected SPUrlZone UrlZone
	{
		get
		{
			return urlZone;
		}
		set
		{
			urlZone = value;
		}
	}

	internal Uri HostSiteUrl
	{
		get
		{
			EnsureUrls();
			return hostSiteUrl;
		}
	}

	internal Uri CorporateCatalogUrl
	{
		get
		{
			EnsureUrls();
			return corporateCatalogUrl;
		}
	}

	internal Guid HostSiteId
	{
		get
		{
			if (hostSiteId == Guid.Empty)
			{
				hostSiteId = GetGuidProperty("__AppCatSiteId");
			}
			return hostSiteId;
		}
		set
		{
			SetProperty("__AppCatSiteId", value);
			hostSiteId = value;
		}
	}

	internal Guid CorporateCatalogId
	{
		get
		{
			if (corporateCatalogId == Guid.Empty)
			{
				corporateCatalogId = GetGuidProperty("__AppCatListId");
			}
			return corporateCatalogId;
		}
		set
		{
			SetProperty("__AppCatListId", value);
			corporateCatalogId = value;
		}
	}

	internal abstract bool PrerequisitesSatisfied { get; }

	internal Uri HostSiteFullUrl
	{
		get
		{
			if (hostSiteFullUrl == null)
			{
				EnsureUrls();
			}
			return hostSiteFullUrl;
		}
	}

	internal SPCorporateCuratedGallerySettingsBase(bool useSPSiteAdministration)
	{
		this.useSPSiteAdministration = useSPSiteAdministration;
	}

	internal void CleanSettings()
	{
		RemoveProperty("__AppCatSiteId");
		RemoveProperty("__AppCatListId");
		OnSettingsCleaned();
	}

	internal void UpdateSettings(string siteUrl, bool checkWebTemplate)
	{
		if (useSPSiteAdministration)
		{
			using (SPSiteAdministration sPSiteAdministration = new SPSiteAdministration(siteUrl))
			{
				UpdateSettings(sPSiteAdministration.Site, checkWebTemplate);
				return;
			}
		}
		using SPSite sPSite = new SPSite(siteUrl);
		using SPSite site = new SPSite(sPSite.ID, UrlZone);
		UpdateSettings(site, checkWebTemplate);
	}

	internal void UpdateSettings(SPSite site, bool checkWebTemplate)
	{
		string errorMessage = null;
		if (IsValidHostSite(site, checkWebTemplate, out errorMessage))
		{
			SPMarketplaceSettings sPMarketplaceSettings = new SPMarketplaceSettings(this);
			bool canPurchaseApps = sPMarketplaceSettings.CanPurchaseApps;
			HostSiteId = site.ID;
			hostSiteUrl = SPResourcePath.ToUri(site.ServerRelativePath, UriKind.Relative);
			hostSiteFullUrl = new Uri(site.Url, UriKind.Absolute);
			sPMarketplaceSettings = new SPMarketplaceSettings(this);
			if (!canPurchaseApps && sPMarketplaceSettings.CanPurchaseApps)
			{
				SPMarketplaceSettings.SendAppPurchaseDataPointValue(enablePurchase: true, site.SiteSubscription != null);
			}
			else if (canPurchaseApps && !sPMarketplaceSettings.CanPurchaseApps)
			{
				SPMarketplaceSettings.SendAppPurchaseDataPointValue(enablePurchase: false, site.SiteSubscription != null);
			}
			SPList corporateCatalogList = SPCorporateCuratedGalleryHelper.GetCorporateCatalogList(site.RootWeb);
			CorporateCatalogId = corporateCatalogList.ID;
			corporateCatalogUrl = SPResourcePath.ToUri(site.ServerRelativePath, UriKind.Relative);
			OnSettingsUpdated();
			return;
		}
		throw new SPException(errorMessage);
	}

	internal bool IsValidHostSite(SPSite site, bool checkWebTemplate, out string errorMessage)
	{
		errorMessage = null;
		if (!ValidHostSiteScope(site, out errorMessage))
		{
			return false;
		}
		if (checkWebTemplate && !string.Equals(site.RootWeb.WebTemplateConfiguration, "APPCATALOG#0", StringComparison.Ordinal))
		{
			ULS.SendTraceTag(1680034u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Site {0} was not created by using App Catalog web template.", site.Url);
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_UnexpectedWebTemplate");
			return false;
		}
		SPList corporateCatalogList = SPCorporateCuratedGalleryHelper.GetCorporateCatalogList(site.RootWeb);
		if (corporateCatalogList == null)
		{
			ULS.SendTraceTag(1680035u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "There is no App Catalog on the root web of site {0}", site.Url);
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_MissingCorporateCatalog");
			return false;
		}
		SPList officeExtensionCatalog = SPCorporateCuratedGalleryHelper.GetOfficeExtensionCatalog(site.RootWeb);
		if (officeExtensionCatalog == null)
		{
			ULS.SendTraceTag(1680065u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "There is no Agave Catalog on the root web of site {0}", site.Url);
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_MissingOfficeExtensionCatalog");
			return false;
		}
		return true;
	}

	internal abstract bool ValidHostSiteScope(SPSite site, out string errorMessage);

	internal abstract void SetProperty(string propertyName, Guid propertyValue);

	internal abstract void SetProperty(string propertyName, string propertyValue);

	internal abstract void RemoveProperty(string propertyName);

	internal abstract Guid GetGuidProperty(string propertyName);

	internal abstract string GetStringProperty(string propertyName);

	internal virtual void OnSettingsUpdated()
	{
	}

	internal virtual void OnSettingsCleaned()
	{
	}

	private void ResetUrls()
	{
		corporateCatalogUrl = null;
		hostSiteUrl = null;
	}

	private void EnsureUrls()
	{
		if (!PrerequisitesSatisfied || !(hostSiteUrl == null))
		{
			return;
		}
		try
		{
			if (useSPSiteAdministration)
			{
				using (SPSiteAdministration sPSiteAdministration = new SPSiteAdministration(HostSiteId))
				{
					if (sPSiteAdministration.RootWeb != null)
					{
						EnsureUrls(sPSiteAdministration.RootWeb);
					}
					return;
				}
			}
			using SPSite sPSite = new SPSite(HostSiteId, UrlZone);
			if (sPSite.RootWeb != null)
			{
				EnsureUrls(sPSite.RootWeb);
			}
		}
		catch (FileNotFoundException)
		{
			ResetUrls();
		}
	}

	private void EnsureUrls(SPWeb rootWeb)
	{
		hostSiteUrl = new Uri(rootWeb.ServerRelativeUrl, UriKind.Relative);
		hostSiteFullUrl = new Uri(rootWeb.Url, UriKind.Absolute);
		corporateCatalogUrl = TryGetListServerRelativeUri(rootWeb, CorporateCatalogId);
	}

	private static Uri TryGetListServerRelativeUri(SPWeb web, Guid listId)
	{
		Uri result = null;
		try
		{
			SPList listById = web.Lists.GetListById(listId, bThrowException: false);
			if (listById != null)
			{
				result = SPResourcePath.ToUri(listById.RootFolder.ServerRelativePath, UriKind.Relative);
			}
		}
		catch (DirectoryNotFoundException)
		{
		}
		return result;
	}
}
