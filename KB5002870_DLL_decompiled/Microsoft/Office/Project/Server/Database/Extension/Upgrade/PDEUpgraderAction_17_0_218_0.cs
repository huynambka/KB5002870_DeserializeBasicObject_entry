using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.218.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_218_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Modify the sproc to export text instead of enums or guids";
}
