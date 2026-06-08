using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.81.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_81_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Changing GetOptimizerWork to not return duplicates for egmt";
}
