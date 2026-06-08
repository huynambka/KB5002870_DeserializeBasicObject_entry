using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.232.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_232_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_GENERATE_PROJECT_ID to include a max bound";
}
