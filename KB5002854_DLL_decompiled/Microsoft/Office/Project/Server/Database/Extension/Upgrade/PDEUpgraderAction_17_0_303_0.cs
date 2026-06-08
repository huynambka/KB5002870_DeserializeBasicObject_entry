using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.303.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_303_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Removing global constraints from temp tables in our stored procedures";
}
