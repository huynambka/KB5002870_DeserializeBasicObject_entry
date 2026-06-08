using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPCorporateCuratedGalleryWebEventReceiver : SPWebEventReceiver
{
	public override void SiteDeleting(SPWebEventProperties properties)
	{
		bool flag = false;
		ULS.SendTraceTag(1843674u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Deleting Corporate Curated Gallery site {0}.", SPResourcePath.GetDecodedUrlOrDefault(properties.FullPath));
		SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(properties.Web);
		SPMarketplaceSettings sPMarketplaceSettings = new SPMarketplaceSettings(settings);
		bool canPurchaseApps = sPMarketplaceSettings.CanPurchaseApps;
		if (settings.HostSiteId == properties.Web.Site.ID)
		{
			try
			{
				settings.CleanSettings();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1120064u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot clean Corporate Curated Gallery settings. {0}", ex.Message);
				properties.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_HostSiteCannotBeDeleted");
				properties.Status = SPEventReceiverStatus.CancelWithError;
				flag = true;
				if (!(ex is SecurityException))
				{
					throw;
				}
			}
			if (!flag && !canPurchaseApps)
			{
				SPMarketplaceSettings.SendAppPurchaseDataPointValue(enablePurchase: true, properties.Web.Site.SiteSubscription != null);
			}
		}
		if (!flag)
		{
			base.SiteDeleting(properties);
		}
	}
}
