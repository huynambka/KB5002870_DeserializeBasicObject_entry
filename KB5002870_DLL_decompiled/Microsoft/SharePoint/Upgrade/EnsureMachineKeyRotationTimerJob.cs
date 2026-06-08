namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.5")]
internal class EnsureMachineKeyRotationTimerJob : SPFarmAction
{
	public override string Description => "Ensure farm level default timer jobs (job-config-machine-key-rotation) have been created.";

	public override void Upgrade()
	{
		base.Farm.TimerService.EnsureDefaultJobs();
	}
}
