using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.248.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_248_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Change MSP_GetResourceWork to support more timescales, add 2 new columns to GetOptimizerWork output";
}
