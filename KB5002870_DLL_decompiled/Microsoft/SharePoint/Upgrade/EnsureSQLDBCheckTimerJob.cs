namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.3")]
internal class EnsureSQLDBCheckTimerJob : SPFarmAction
{
	public override string Description => "Ensure farm level default timer jobs (job-SQLDBCheckTimerJob) have been created.";

	public override void Upgrade()
	{
		base.Farm.TimerService.EnsureDefaultJobs();
	}
}
