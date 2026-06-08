using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.298.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_298_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update WASSN_SEND_UPDATE_NEEDED flag when WASSN_ACTUALS_PENDING is null";
}
