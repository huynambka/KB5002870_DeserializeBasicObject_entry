using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.133.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_133_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove status transactions of resource not existing";
}
