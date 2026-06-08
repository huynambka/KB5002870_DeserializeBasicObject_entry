using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.75.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_75_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Changing sproc MSP_WEB_SP_QRY_GetDBCleanableProjects to include projects which only appear in pub or rep after a previous delete attempt failed";
}
