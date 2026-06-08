using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.1.0")]
internal class DummyUpgrader : SearchServiceAction
{
	public override string Description => "Dummy upgrade action.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(2474255u, "Finished dummy upgrader.");
	}
}
