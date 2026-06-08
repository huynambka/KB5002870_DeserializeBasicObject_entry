namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.25.0")]
internal class DummyWebAction : SPWebWssAction
{
	public override string Description => "Dummy web action";

	public override void Upgrade()
	{
	}
}
