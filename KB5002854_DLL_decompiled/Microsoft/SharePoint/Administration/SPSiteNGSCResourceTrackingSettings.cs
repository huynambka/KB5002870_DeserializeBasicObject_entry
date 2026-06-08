using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration;

internal class SPSiteNGSCResourceTrackingSettings : SPResourceTrackingSettingsWithCache
{
	internal override SPResourceTallyType ResourceTallyType => SPResourceTallyType.SiteNGSC;

	internal SPSiteNGSCResourceTrackingSettings(SPFarm farm)
		: base(farm)
	{
	}

	public SPSiteNGSCResourceTrackingSettings()
	{
	}

	internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
	{
		SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
		if (contextWebApplication != null)
		{
			return contextWebApplication.SyncClientThrottlingSettings.SiteResourceTrackingSettings;
		}
		return null;
	}
}
