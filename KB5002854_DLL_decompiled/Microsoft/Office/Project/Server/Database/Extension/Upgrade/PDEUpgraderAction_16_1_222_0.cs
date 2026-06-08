using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.222.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_222_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix resource custom field values deletion";
}
