using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.250.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_250_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update UDT for UserProperties";
}
