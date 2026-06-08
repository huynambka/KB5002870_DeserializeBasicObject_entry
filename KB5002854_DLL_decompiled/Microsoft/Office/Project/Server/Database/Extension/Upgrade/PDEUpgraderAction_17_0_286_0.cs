using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.286.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_286_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update TASK_SVP and TASK_CVP calculation in MSP_SSP_READ_PROJECT_DATA, MSP_PROJECT_ReadProjects and bind it within range of -100% to 100%";
}
