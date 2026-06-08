using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.197.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_197_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix for local project resource deleted when project is saved";
}
