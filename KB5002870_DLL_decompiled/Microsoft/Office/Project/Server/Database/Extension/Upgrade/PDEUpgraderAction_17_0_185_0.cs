using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.185.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_185_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Take 2 of MSP_WEB_SP_QRY_Statusing_ReadTimePhasedDataForAssignments_Optimized as an optimized version for MSP_WEB_SP_QRY_Statusing_ReadTimePhasedDataForAssignments";
}
