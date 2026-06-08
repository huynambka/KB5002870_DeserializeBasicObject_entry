using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.84.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_84_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix MSP_WEB_SP_QRY_GetAssnToAddToTimesheet to handle the case of tasks whose parents have been deleted";
}
