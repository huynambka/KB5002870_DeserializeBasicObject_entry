using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.137.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_137_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Cleaning up MSP_WEB_SP_QRY_ReadCustomFieldViewFields";
}
