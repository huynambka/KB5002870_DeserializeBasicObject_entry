using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.117.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_117_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add sprocs to delete reporting rows using a list of guids instead of one at a time";
}
