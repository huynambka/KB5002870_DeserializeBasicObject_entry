using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.DLC.Upgrade;

[TargetSchemaVersion("15.0.1.0")]
internal sealed class DummyAction2 : DlcPrejoinedFarmAction
{
	public override string Description => "Dummy Action";

	public override void Upgrade()
	{
	}
}
