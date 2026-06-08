using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.203.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_203_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Adding a sproc to return resource plan migration summary";
}
