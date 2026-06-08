using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.51.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_51_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Ignore mod_date, created_date, deleted_date in a few stored procedures";
}
