using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.159.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_159_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Allow Publish in single Queue message";
}
