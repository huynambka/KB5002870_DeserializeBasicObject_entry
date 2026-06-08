using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.182.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_182_0 : EmptyDatabaseUpgrader
{
	public override string Description => "MSP_WEB_SP_QRY_Statusing_ReadTimePhasedDataForAssignments_Optimized as an optimized version for MSP_WEB_SP_QRY_Statusing_ReadTimePhasedDataForAssignments";
}
