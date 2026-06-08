namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.1.0")]
internal class InitialUsageDatabaseAction : SPUsageDatabaseAction
{
	public override string Description => "Placeholder upgrade action for Usage Database (no actual operation is performed).";

	public override void Upgrade()
	{
	}
}
