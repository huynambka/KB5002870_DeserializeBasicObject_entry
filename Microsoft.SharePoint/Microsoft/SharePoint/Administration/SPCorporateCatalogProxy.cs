using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006AB RID: 1707
	internal class SPCorporateCatalogProxy : ISPCorporateCatalogProxy
	{
		// Token: 0x06004332 RID: 17202 RVA: 0x00213690 File Offset: 0x00211890
		public List<InternalAppStateInfo> GetAppStateInfoCollection(Guid webApplicationId, Guid subscriptionId)
		{
			List<InternalAppStateInfo> list = new List<InternalAppStateInfo>();
			try
			{
				SPCorporateCuratedGallerySettingsBase spcorporateCuratedGallerySettingsBase;
				if (subscriptionId == Guid.Empty)
				{
					spcorporateCuratedGallerySettingsBase = new SPCorporateCuratedGallerySettings(webApplicationId);
				}
				else
				{
					spcorporateCuratedGallerySettingsBase = new SPTenantCorporateCuratedGallerySettings(subscriptionId);
				}
				if (spcorporateCuratedGallerySettingsBase.HostSiteUrl != null)
				{
					using (SPTenantCorporateCatalogAccessor sptenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(spcorporateCuratedGallerySettingsBase, null))
					{
						list = sptenantCorporateCatalogAccessor.GetLatestAppStates();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1975771U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Monitorable, "Failed to fetch app states from app catalog with subscriptio Id {0} and web application Id {1}. Error: {2}", new object[] { subscriptionId, webApplicationId, ex });
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
			}
			return list;
		}
	}
}
