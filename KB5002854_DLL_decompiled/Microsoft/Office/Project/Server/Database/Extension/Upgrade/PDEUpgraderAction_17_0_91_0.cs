using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.91.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_91_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove orphan assignment during reporting project publish";
}
