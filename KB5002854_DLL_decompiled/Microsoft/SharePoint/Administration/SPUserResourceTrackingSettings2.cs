using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration;

internal class SPUserResourceTrackingSettings2 : SPResourceTrackingSettingsWithCache
{
	internal override SPResourceTallyType ResourceTallyType => SPResourceTallyType.User2;

	internal SPUserResourceTrackingSettings2(SPFarm farm)
		: base(farm)
	{
	}

	public SPUserResourceTrackingSettings2()
	{
	}

	internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
	{
		SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
		if (contextWebApplication != null)
		{
			return contextWebApplication.UserResourceTrackingSettings2;
		}
		return null;
	}
}
