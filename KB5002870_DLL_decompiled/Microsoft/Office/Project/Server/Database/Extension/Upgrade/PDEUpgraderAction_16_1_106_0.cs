using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.106.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_106_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_PROJECT_ADD_PCS_WORKER sproc";
}
