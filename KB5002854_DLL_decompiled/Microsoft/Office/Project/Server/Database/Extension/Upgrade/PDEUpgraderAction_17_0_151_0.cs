using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.151.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_151_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add shadow tables to MSP_SSP_DELETE_PROJECT_DATA";
}
