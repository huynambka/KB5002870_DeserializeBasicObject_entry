using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.210.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_210_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Convert NULL to empty string for MSP_ENGAGEMENTS.EGMT_NAME";
}
