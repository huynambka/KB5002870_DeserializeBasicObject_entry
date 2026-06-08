using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.132.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_132_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix reentrancy of MSP_SSP_DELETE_PROJECT_DATA.";
}
