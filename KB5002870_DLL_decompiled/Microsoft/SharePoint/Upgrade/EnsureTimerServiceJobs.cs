namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.1.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
internal class EnsureTimerServiceJobs : SPFarmAction
{
	public override string Description => "Ensure farm level default SharePoint Foundation timer jobs have been created.";

	public override void Upgrade()
	{
		base.Farm.TimerService.EnsureDefaultJobs();
	}
}
