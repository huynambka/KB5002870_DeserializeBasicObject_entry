using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.258.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_258_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Filter project list and keep only existing projects";
}
