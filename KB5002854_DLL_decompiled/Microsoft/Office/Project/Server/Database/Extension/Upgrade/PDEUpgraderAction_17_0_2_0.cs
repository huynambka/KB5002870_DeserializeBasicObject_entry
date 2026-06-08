using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.2.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_2_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add Project Identifier to basic project info in draft";
}
