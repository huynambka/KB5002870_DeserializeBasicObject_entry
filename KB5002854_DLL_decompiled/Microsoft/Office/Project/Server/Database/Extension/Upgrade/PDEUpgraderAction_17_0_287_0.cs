using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.287.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_287_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix the recreation of association views on upgrade";
}
