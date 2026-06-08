using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPCorporateCuratedGallerySettingsFactory
{
	internal static SPCorporateCuratedGallerySettingsBase GetSettings(SPWeb web)
	{
		return GetSettings(web.Site);
	}

	internal static SPCorporateCuratedGallerySettingsBase GetSettings(SPSite site)
	{
		if (site.SiteSubscription != null)
		{
			return new SPTenantCorporateCuratedGallerySettings(site);
		}
		return new SPCorporateCuratedGallerySettings(site.WebApplication);
	}

	internal static bool IsSPCorporateCuratedGallery(SPSite site)
	{
		try
		{
			SPCorporateCuratedGallerySettingsBase settings = GetSettings(site);
			return settings.HostSiteId.Equals(site.SiteId);
		}
		catch (Exception exception)
		{
			if (MarketplaceUtilities.IsCriticalException(exception))
			{
				throw;
			}
			return false;
		}
	}
}
