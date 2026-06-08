using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.240.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_240_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add back missing sproc MSP_Epm_CleanFixedCostAssignmentByDay";
}
