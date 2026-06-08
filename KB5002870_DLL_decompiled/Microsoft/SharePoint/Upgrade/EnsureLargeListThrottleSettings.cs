using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.6.0")]
internal class EnsureLargeListThrottleSettings : SPWebApplicationAction
{
	public override string Description => "Ensure that the default LargeList Throttle settings exists for the web application.";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		if (!(wssWebApplication is SPAdministrationWebApplication))
		{
			SPLargeListThrottleSettings.EnsureDefaultSettings(wssWebApplication);
		}
	}
}
