using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.4.0", FromBuild = "12.0.0.4518", ToBuild = "16.0.0.0")]
internal class EnsureWebApplicationJobs : SPWebApplicationAction
{
	public override string Description => "Ensure default job definitions exist for the web application.";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		if (!(wssWebApplication is SPAdministrationWebApplication))
		{
			SPTimerService.EnsureDefaultWebApplicationJobs(wssWebApplication);
		}
	}
}
