using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.271.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_271_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Don't compute user sync diffs if no projects are affected";
}
