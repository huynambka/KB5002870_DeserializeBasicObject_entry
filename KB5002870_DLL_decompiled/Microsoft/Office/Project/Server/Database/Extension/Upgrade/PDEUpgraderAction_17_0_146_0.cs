using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.146.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_146_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Recreate task saved row for saved transactions";
}
