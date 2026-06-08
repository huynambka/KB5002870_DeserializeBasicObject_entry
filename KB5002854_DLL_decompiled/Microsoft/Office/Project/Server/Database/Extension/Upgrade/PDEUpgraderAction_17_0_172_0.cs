using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.172.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_172_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add instrumented copies of several security procedures and functions";
}
