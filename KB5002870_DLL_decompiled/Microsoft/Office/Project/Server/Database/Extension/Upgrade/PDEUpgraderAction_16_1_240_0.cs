using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.240.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_240_0 : EmptyDatabaseUpgrader
{
	public override string Description => "MSP_ReadResourcePlan and variations of it time out. Stop joining with FAC tables. ";
}
