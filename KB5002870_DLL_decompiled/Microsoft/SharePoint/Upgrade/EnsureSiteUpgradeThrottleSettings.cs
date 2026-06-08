using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.5.0")]
internal class EnsureSiteUpgradeThrottleSettings : SPWebApplicationAction
{
	public override string Description => "Ensure that the default Site Upgrade Throttle settings exists for the web application.";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		SPSiteUpgradeThrottleSettings.EnsureDefaultSettings(wssWebApplication);
	}
}
