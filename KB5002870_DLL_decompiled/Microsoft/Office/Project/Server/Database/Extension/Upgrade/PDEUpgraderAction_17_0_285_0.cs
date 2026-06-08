using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.285.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_285_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add the TASK_EXT_TASK_ID to select list of MSP_SSP_READ_PROJECT_DATA";
}
