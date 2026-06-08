using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.228.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_228_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Adding a sproc that removes fields from existing view definitions and cleans up user persisted properties for those views.";
}
