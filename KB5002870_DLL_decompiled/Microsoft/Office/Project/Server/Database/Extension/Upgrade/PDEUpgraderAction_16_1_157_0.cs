using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.157.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_157_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Move Data IO conflict detection logic to SQL.";
}
