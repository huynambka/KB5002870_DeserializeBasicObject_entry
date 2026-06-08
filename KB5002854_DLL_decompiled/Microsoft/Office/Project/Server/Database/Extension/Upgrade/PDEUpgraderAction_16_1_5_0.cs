using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.5.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_5_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add sproc to get data for project center callout";
}
