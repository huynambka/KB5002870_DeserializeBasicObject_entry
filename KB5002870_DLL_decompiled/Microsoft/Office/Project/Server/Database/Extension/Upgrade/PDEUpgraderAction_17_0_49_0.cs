using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.49.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_49_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_SSP_READ_SCHEDULING_PROJECT_DATA to read FinishSlack/StartSlack (for formula calculation without SSP scheduling)";
}
