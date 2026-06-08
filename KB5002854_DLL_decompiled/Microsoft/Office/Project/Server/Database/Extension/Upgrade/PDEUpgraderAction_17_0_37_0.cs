using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.37.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_37_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_WEB_SP_QRY_CreateSavedTasksForProject to work when there are multiple transactions for the same assignment";
}
