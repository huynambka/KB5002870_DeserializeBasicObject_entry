using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration;

internal class SPDatabaseResourceTrackingSettings : SPResourceTrackingSettingsWithCache
{
	internal override SPResourceTallyType ResourceTallyType => SPResourceTallyType.Database;

	internal SPDatabaseResourceTrackingSettings(SPFarm farm)
		: base(farm)
	{
	}

	public SPDatabaseResourceTrackingSettings()
	{
	}

	internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
	{
		SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
		if (contextWebApplication != null)
		{
			return contextWebApplication.DatabaseResourceTrackingSettings;
		}
		return null;
	}
}
