using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.83.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_83_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Adding sproc MSP_WEB_SP_QRY_GetOrphanProjects which fetches orphan projects which only appear in pub or rep after a previous delete attempt failed ";
}
