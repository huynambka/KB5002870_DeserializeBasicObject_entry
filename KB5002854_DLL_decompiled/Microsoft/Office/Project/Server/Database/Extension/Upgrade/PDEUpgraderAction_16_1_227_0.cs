using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.227.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_227_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add MSP_PROJECT_GENERATE_PROJECT_ID procedure";
}
