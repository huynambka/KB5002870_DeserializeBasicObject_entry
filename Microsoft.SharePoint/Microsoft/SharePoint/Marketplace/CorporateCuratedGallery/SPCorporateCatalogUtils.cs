using System;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CA7 RID: 7335
	public class SPCorporateCatalogUtils
	{
		// Token: 0x060122A5 RID: 74405 RVA: 0x006FC6B4 File Offset: 0x006FA8B4
		public SPSite GetTenantCorporateCatalogSite(SPWeb web)
		{
			Guid guid = Guid.Empty;
			try
			{
				SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(web);
				guid = settings.HostSiteId;
			}
			catch (Exception ex)
			{
				if (web != null)
				{
					ULS.SendTraceTag(20726289U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to get corporate gallery site for web {0}. {1}", new object[]
					{
						web.ID,
						ex.ToString()
					});
				}
				else
				{
					ULS.SendTraceTag(20726290U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "null web object passed to GetCorporateCatalogSite.");
				}
				throw;
			}
			if (guid != Guid.Empty)
			{
				try
				{
					return new SPSite(guid, web.Site.Zone);
				}
				catch (FileNotFoundException ex2)
				{
					if (SPKillSwitch.IsActivated(SPCorporateCatalogUtils.HandleFileNotFoundExceptionKillSwitch, "2/15/2018", "Handle file not found exception when loading site"))
					{
						throw;
					}
					ULS.SendTraceTag(36259721U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to open siteID {0}.  Corporate Catalog not returned.  Error: {1}", new object[] { guid, ex2 });
				}
			}
			return null;
		}

		// Token: 0x060122A6 RID: 74406 RVA: 0x006FC7C0 File Offset: 0x006FA9C0
		public bool IsSiteCollectionCorporateCatalogOn(SPWeb web)
		{
			return SPSiteCollectionCorporateCatalogAccessor.IsCorporateCatalogOn(web, false);
		}

		// Token: 0x060122A7 RID: 74407 RVA: 0x006FC7C9 File Offset: 0x006FA9C9
		public bool IsTenantCorporateCatalogOn(SPWeb web)
		{
			return SPTenantCorporateCatalogAccessor.IsCorporateCatalogOn(web);
		}

		// Token: 0x060122A8 RID: 74408 RVA: 0x006FC7D4 File Offset: 0x006FA9D4
		public bool IsTenantCorporateCatalogOn(SPWebApplication webApplication)
		{
			SPCorporateCuratedGallerySettings spcorporateCuratedGallerySettings = new SPCorporateCuratedGallerySettings(webApplication);
			if (spcorporateCuratedGallerySettings.HostSiteId != Guid.Empty)
			{
				return true;
			}
			ULS.SendTraceTag(20726291U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Catalog has not been created for the current web application.");
			return false;
		}

		// Token: 0x060122A9 RID: 74409 RVA: 0x006FC814 File Offset: 0x006FAA14
		internal SPCorporateCatalogAccessorBase GetCorporateCatalog(SPAppMetadataCatalogType catalogType, SPWeb currentWeb)
		{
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
			}
			if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog"))
			{
				ULS.SendTraceTag(20726292U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "GetCorporateCatalog called with a non existing catalog type: {0}", new object[] { catalogType });
				throw new ArgumentException("catalogType");
			}
			return new SPTenantCorporateCatalogAccessor(SPContext.Current.Web);
		}

		// Token: 0x0400BD0E RID: 48398
		private static Guid HandleFileNotFoundExceptionKillSwitch = new Guid("{9B2BB651-FEC2-484E-8DE3-A4E08972AE4E}");
	}
}
