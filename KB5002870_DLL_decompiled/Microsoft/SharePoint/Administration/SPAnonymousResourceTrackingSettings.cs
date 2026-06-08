using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration;

internal class SPAnonymousResourceTrackingSettings : SPResourceTrackingSettingsWithCache
{
	internal override SPResourceTallyType ResourceTallyType => SPResourceTallyType.Anonymous;

	internal SPAnonymousResourceTrackingSettings(SPFarm farm)
		: base(farm)
	{
	}

	public SPAnonymousResourceTrackingSettings()
	{
	}

	internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
	{
		SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
		if (contextWebApplication != null)
		{
			return contextWebApplication.AnonymousResourceTrackingSettings;
		}
		return null;
	}
}
