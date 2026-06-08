using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration;

internal class SPSiteSubscriptionResourceTrackingSettings : SPResourceTrackingSettingsWithCache
{
	internal override SPResourceTallyType ResourceTallyType => SPResourceTallyType.SiteSubscription;

	internal SPSiteSubscriptionResourceTrackingSettings(SPFarm farm)
		: base(farm)
	{
	}

	public SPSiteSubscriptionResourceTrackingSettings()
	{
	}

	internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
	{
		SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
		if (contextWebApplication != null)
		{
			return contextWebApplication.SiteSubscriptionResourceTrackingSettings;
		}
		return null;
	}
}
