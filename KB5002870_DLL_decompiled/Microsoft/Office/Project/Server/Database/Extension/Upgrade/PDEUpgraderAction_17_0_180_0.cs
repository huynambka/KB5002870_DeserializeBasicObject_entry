using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.180.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_180_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add RES_IS_TEAM to minimal permission sproc";
}
