using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.148.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_148_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_Epm_InsertTaskByDay4 and MSP_Epm_InsertTaskBaselineByDay3 to improve performance";
}
