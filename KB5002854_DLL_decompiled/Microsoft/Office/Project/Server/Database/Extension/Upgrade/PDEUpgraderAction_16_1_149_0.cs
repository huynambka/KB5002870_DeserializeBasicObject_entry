using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.149.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_149_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update DRAFTSCHEMA.MSP_WINPROJ_TASK_CUSTOM_FIELD_VALUES_BATCH_UPDATE and DRAFTSCHEMA.MSP_WINPROJ_ASSN_CUSTOM_FIELD_VALUES_BATCH_UPDATE";
}
