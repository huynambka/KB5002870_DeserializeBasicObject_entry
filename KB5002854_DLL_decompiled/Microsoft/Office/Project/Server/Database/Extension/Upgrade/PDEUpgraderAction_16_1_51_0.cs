using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.51.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_51_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Added DISTINCT to MSP_ProjQ_Get_Status_Of_Jobs_List to prevent it from returning dup rows (due to READUNCOMMITTED)";
}
