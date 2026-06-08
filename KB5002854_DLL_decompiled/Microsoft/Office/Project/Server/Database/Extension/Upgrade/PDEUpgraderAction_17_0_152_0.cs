using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.152.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_152_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Modify MSP_Epm_InsertTask, MSP_Epm_UpdateTask, MSP_Epm_InsertAssignmentByDay, MSP_Epm_InsertAssignmentBudgetByDay and MSP_Epm_InsertAssignmentBaselineByDay to improve performance";
}
