using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CA3 RID: 7331
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPCorporateCuratedGalleryWebEventReceiver : SPWebEventReceiver
	{
		// Token: 0x06012289 RID: 74377 RVA: 0x006FB234 File Offset: 0x006F9434
		public override void SiteDeleting(SPWebEventProperties properties)
		{
			bool flag = false;
			ULS.SendTraceTag(1843674U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Deleting Corporate Curated Gallery site {0}.", new object[] { SPResourcePath.GetDecodedUrlOrDefault(properties.FullPath) });
			SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(properties.Web);
			SPMarketplaceSettings spmarketplaceSettings = new SPMarketplaceSettings(settings);
			bool canPurchaseApps = spmarketplaceSettings.CanPurchaseApps;
			if (settings.HostSiteId == properties.Web.Site.ID)
			{
				try
				{
					settings.CleanSettings();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1120064U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot clean Corporate Curated Gallery settings. {0}", new object[] { ex.Message });
					properties.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_HostSiteCannotBeDeleted", new object[0]);
					properties.Status = SPEventReceiverStatus.CancelWithError;
					flag = true;
					if (!(ex is SecurityException))
					{
						throw;
					}
				}
				if (!flag && !canPurchaseApps)
				{
					SPMarketplaceSettings.SendAppPurchaseDataPointValue(true, properties.Web.Site.SiteSubscription != null);
				}
			}
			if (!flag)
			{
				base.SiteDeleting(properties);
			}
		}
	}
}
