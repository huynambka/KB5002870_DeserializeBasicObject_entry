using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.190.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_190_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Adding modified sprocs for MSP_Epm_ResetFixedCostAssignment to cleanup corresponding baseline rows from RDB schema";
}
