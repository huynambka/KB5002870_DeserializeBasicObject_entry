using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.234.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_234_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix End date issue";
}
