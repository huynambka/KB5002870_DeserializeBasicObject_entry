using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.243.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_243_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Export user properties";
}
