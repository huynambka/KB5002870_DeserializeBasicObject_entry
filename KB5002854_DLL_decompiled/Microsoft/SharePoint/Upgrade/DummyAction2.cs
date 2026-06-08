namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.1.0")]
internal class DummyAction2 : SPConfigurationDatabaseAction2
{
	public override string Description => "Dummy action.";

	public override void Upgrade()
	{
	}
}
