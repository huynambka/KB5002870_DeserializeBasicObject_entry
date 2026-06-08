using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.195.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_195_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Restrict Views dropdown to stop displaying unviewable views";
}
