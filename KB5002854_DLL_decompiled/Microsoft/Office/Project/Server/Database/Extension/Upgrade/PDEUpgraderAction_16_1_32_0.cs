using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.32.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_32_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add Analytics Sprocs";
}
