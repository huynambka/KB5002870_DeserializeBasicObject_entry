using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.118.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_118_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Move the back compat windows to a newer version";
}
