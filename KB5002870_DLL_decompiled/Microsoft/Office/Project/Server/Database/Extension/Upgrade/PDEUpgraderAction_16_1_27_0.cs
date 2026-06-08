using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.27.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_27_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Move defrag sproc to pub";
}
