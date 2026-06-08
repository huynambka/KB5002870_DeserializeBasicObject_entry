namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.13.0")]
internal class EnsureHybridTimerServiceJobs : SPFarmAction
{
	public override string Description => "Ensure farm level hybrid timer job has been created.";

	public override void Upgrade()
	{
		if (!SPGlobal.IsSPO)
		{
			base.Farm.TimerService.EnsureDefaultJobs();
		}
	}
}
