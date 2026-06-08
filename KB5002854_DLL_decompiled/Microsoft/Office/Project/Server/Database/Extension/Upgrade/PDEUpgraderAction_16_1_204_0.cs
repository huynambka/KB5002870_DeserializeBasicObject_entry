using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.204.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_204_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Moving the back-compat window to 16.1.177.1000, build 16.0.4002.1200";
}
