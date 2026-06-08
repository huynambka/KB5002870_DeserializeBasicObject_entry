using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.140.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_140_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add NOLOCK hint to MSP_TASK_CUSTOM_FIELD_VALUES_PROJECT_SUMMARY_VIEW";
}
