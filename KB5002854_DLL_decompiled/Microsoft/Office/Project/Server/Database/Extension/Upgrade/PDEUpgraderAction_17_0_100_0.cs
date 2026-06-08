using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.100.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_100_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Edit MSP_WEB_SP_QRY_DeleteViewReportsForViewID to return status and Improve error message for customer when all views of a type are deleted";
}
