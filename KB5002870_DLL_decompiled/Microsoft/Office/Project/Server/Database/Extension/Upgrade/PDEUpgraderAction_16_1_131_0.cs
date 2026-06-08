using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.131.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_131_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Updated application locks used when writing to the queue groups table.";
}
