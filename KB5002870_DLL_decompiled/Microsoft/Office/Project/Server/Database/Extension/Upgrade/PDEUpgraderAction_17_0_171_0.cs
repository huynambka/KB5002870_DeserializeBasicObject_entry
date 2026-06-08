using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.171.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_171_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add hints to force clustered index usage for MSP_SECURITY_PROJECTS_MANAGERS_VIEW";
}
