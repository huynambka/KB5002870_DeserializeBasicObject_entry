using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.132.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_132_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Updated MSP_DELETE_PWA_INSTANCE to return 1237 on timeout.";
}
