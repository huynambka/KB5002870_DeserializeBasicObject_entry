using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.54.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_54_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Get Available View For Type";
}
