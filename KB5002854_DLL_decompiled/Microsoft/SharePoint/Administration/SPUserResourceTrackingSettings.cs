using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration;

internal class SPUserResourceTrackingSettings : SPResourceTrackingSettingsWithCache
{
	internal override SPResourceTallyType ResourceTallyType => SPResourceTallyType.User;

	internal SPUserResourceTrackingSettings(SPFarm farm)
		: base(farm)
	{
	}

	public SPUserResourceTrackingSettings()
	{
	}

	internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
	{
		SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
		if (contextWebApplication != null)
		{
			return contextWebApplication.UserResourceTrackingSettings;
		}
		return null;
	}
}
