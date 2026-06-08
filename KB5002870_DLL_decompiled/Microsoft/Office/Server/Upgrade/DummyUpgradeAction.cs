using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

[TargetSchemaVersion("15.0.1.0")]
internal class DummyUpgradeAction : OsrvPrejoinedFarmAction
{
	public override string Description => "Dummy upgrade action.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(2467591u, "Finished dummy upgrade action.");
	}
}
