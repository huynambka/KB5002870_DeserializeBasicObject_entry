using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.136.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_136_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Convert the Admin Delete Resources page to use TVPs";
}
