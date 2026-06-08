using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.3.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_3_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix cube time filtering";
}
