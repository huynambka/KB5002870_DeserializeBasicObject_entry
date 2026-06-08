using System;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

public class SPCorporateCatalogUtils
{
	private static Guid HandleFileNotFoundExceptionKillSwitch = new Guid("{9B2BB651-FEC2-484E-8DE3-A4E08972AE4E}");

	public SPSite GetTenantCorporateCatalogSite(SPWeb web)
	{
		Guid empty = Guid.Empty;
		try
		{
			SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(web);
			empty = settings.HostSiteId;
		}
		catch (Exception ex)
		{
			if (web != null)
			{
				ULS.SendTraceTag(20726289u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to get corporate gallery site for web {0}. {1}", web.ID, ex.ToString());
			}
			else
			{
				ULS.SendTraceTag(20726290u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "null web object passed to GetCorporateCatalogSite.");
			}
			throw;
		}
		if (empty != Guid.Empty)
		{
			try
			{
				return new SPSite(empty, web.Site.Zone);
			}
			catch (FileNotFoundException ex2)
			{
				if (SPKillSwitch.IsActivated(HandleFileNotFoundExceptionKillSwitch, "2/15/2018", "Handle file not found exception when loading site"))
				{
					throw;
				}
				ULS.SendTraceTag(36259721u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to open siteID {0}.  Corporate Catalog not returned.  Error: {1}", empty, ex2);
			}
		}
		return null;
	}

	public bool IsSiteCollectionCorporateCatalogOn(SPWeb web)
	{
		return SPSiteCollectionCorporateCatalogAccessor.IsCorporateCatalogOn(web);
	}

	public bool IsTenantCorporateCatalogOn(SPWeb web)
	{
		return SPTenantCorporateCatalogAccessor.IsCorporateCatalogOn(web);
	}

	public bool IsTenantCorporateCatalogOn(SPWebApplication webApplication)
	{
		SPCorporateCuratedGallerySettings sPCorporateCuratedGallerySettings = new SPCorporateCuratedGallerySettings(webApplication);
		if (sPCorporateCuratedGallerySettings.HostSiteId != Guid.Empty)
		{
			return true;
		}
		ULS.SendTraceTag(20726291u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Catalog has not been created for the current web application.");
		return false;
	}

	internal SPCorporateCatalogAccessorBase GetCorporateCatalog(SPAppMetadataCatalogType catalogType, SPWeb currentWeb)
	{
		SPCorporateCatalogAccessorBase sPCorporateCatalogAccessorBase = null;
		switch (catalogType)
		{
		case SPAppMetadataCatalogType.Corporate:
			return new SPTenantCorporateCatalogAccessor(SPContext.Current.Web);
		case SPAppMetadataCatalogType.SiteCollectionCorporate:
			if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog"))
			{
				return new SPSiteCollectionCorporateCatalogAccessor(SPContext.Current.Web);
			}
			return new SPTenantCorporateCatalogAccessor(SPContext.Current.Web);
		default:
			if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog"))
			{
				ULS.SendTraceTag(20726292u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "GetCorporateCatalog called with a non existing catalog type: {0}", catalogType);
				throw new ArgumentException("catalogType");
			}
			return new SPTenantCorporateCatalogAccessor(SPContext.Current.Web);
		}
	}
}
