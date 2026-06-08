using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.180.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_180_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add MOD_DATE to the field set returned by MSP_WEB_SP_QRY_Statusing_ReadStatus.";
}
