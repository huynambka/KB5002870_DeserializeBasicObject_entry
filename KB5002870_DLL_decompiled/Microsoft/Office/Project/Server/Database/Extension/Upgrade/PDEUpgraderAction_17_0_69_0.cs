using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.69.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_69_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update SQL sprocs and data sets to make then return/read status Manager column at task level";
}
