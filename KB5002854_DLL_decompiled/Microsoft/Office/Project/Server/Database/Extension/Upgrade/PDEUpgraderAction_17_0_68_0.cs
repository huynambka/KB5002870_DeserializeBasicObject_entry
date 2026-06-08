using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.68.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_68_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove unused publishing and backup restore sprocs";
}
