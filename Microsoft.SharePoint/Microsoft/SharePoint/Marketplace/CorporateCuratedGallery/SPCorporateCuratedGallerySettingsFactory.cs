using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CAD RID: 7341
	internal class SPCorporateCuratedGallerySettingsFactory
	{
		// Token: 0x060122FF RID: 74495 RVA: 0x006FE1BD File Offset: 0x006FC3BD
		internal static SPCorporateCuratedGallerySettingsBase GetSettings(SPWeb web)
		{
			return SPCorporateCuratedGallerySettingsFactory.GetSettings(web.Site);
		}

		// Token: 0x06012300 RID: 74496 RVA: 0x006FE1CA File Offset: 0x006FC3CA
		internal static SPCorporateCuratedGallerySettingsBase GetSettings(SPSite site)
		{
			if (site.SiteSubscription != null)
			{
				return new SPTenantCorporateCuratedGallerySettings(site);
			}
			return new SPCorporateCuratedGallerySettings(site.WebApplication);
		}

		// Token: 0x06012301 RID: 74497 RVA: 0x006FE1E8 File Offset: 0x006FC3E8
		internal static bool IsSPCorporateCuratedGallery(SPSite site)
		{
			bool flag;
			try
			{
				SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(site);
				flag = settings.HostSiteId.Equals(site.SiteId);
			}
			catch (Exception ex)
			{
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
				flag = false;
			}
			return flag;
		}
	}
}
