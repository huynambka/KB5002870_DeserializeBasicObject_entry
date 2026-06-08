using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.13.0", FromBuild = "14.0.4006.1000", ToBuild = "14.0.4127.9999")]
internal class Beta1ToBeta2HttpThrottleSettingsUpgrade : SPWebApplicationAction
{
	public override string Description => "Replace Beta 1 Throttle settings to the Beta 2 version";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		base.Log.DebugTag(2458755u, string.Format(CultureInfo.InvariantCulture, "Upgrade Http Throttle settings for web app {0} from Beta 1 to Beta 2", new object[1] { wssWebApplication.Name }));
		if (!(wssWebApplication is SPAdministrationWebApplication))
		{
			SPHttpThrottleSettings httpThrottleSettings = wssWebApplication.HttpThrottleSettings;
			httpThrottleSettings.Delete();
			SPHttpThrottleSettings.EnsureHttpThrottleSettings(wssWebApplication);
		}
	}
}
