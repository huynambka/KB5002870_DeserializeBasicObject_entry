namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.1.0")]
internal class DummyUpgrader : SPPrejoinedFarmAction
{
	public override string Description => "Dummy upgrade action.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458432u, "Finished dummy upgrade action.");
	}
}
