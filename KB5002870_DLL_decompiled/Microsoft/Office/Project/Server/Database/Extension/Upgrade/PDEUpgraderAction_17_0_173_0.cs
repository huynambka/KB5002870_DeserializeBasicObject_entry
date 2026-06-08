using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.173.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_173_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add hints to force clustered index usage for MSP_SECURITY_RELATIONS_VIEW";
}
