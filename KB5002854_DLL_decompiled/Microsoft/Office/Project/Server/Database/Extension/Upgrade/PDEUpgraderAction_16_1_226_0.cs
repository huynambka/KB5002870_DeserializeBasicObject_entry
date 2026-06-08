using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.226.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_226_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix resource plans publishing shadow sprocs";
}
