using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.41.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_41_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update decimal scale for Capacity Planning Sprocs and Functions";
}
