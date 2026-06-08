using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.119.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_119_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Updated sproc MSP_Epm_DeleteWorkflowStage and MSP_Epm_DeleteEnterpriseProjectType to just delete/update dependent rows.";
}
