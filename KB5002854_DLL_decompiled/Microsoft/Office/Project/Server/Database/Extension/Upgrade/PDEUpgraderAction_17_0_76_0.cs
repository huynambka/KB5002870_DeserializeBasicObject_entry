using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.76.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_76_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Modifying sprocs for Optimizer Portfolio Analysis";
}
