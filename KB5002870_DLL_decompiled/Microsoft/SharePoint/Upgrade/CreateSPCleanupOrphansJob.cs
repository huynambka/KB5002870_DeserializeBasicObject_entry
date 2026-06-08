namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.24.0")]
internal class CreateSPCleanupOrphansJob : SPWebApplicationAction
{
	public override string Description => "Create SPCleanupOrphans timer job.";

	public override void Upgrade()
	{
	}
}
