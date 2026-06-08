using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.272.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_272_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fixup on-prem db view creation on upgrade.";
}
