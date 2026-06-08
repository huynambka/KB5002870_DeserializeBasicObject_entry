namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.1.1")]
internal class InitialSiteMapDatabaseAction : SPTimerServiceDatabaseAction
{
	public override string Description => "Placeholder upgrade action for TimerService Database (no actual operation is performed).";

	public override void Upgrade()
	{
	}
}
