using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPCorporateCatalogProxy : ISPCorporateCatalogProxy
{
	public List<InternalAppStateInfo> GetAppStateInfoCollection(Guid webApplicationId, Guid subscriptionId)
	{
		List<InternalAppStateInfo> result = new List<InternalAppStateInfo>();
		try
		{
			SPCorporateCuratedGallerySettingsBase sPCorporateCuratedGallerySettingsBase = null;
			sPCorporateCuratedGallerySettingsBase = ((!(subscriptionId == Guid.Empty)) ? ((SPCorporateCuratedGallerySettingsBase)new SPTenantCorporateCuratedGallerySettings(subscriptionId)) : ((SPCorporateCuratedGallerySettingsBase)new SPCorporateCuratedGallerySettings(webApplicationId)));
			if (sPCorporateCuratedGallerySettingsBase.HostSiteUrl != null)
			{
				using SPTenantCorporateCatalogAccessor sPTenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(sPCorporateCuratedGallerySettingsBase, null);
				result = sPTenantCorporateCatalogAccessor.GetLatestAppStates();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1975771u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Monitorable, "Failed to fetch app states from app catalog with subscriptio Id {0} and web application Id {1}. Error: {2}", subscriptionId, webApplicationId, ex);
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				throw;
			}
		}
		return result;
	}
}
