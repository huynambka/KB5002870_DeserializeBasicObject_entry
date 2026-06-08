using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.150.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_150_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update PUBSCHEMA.MSP_PUBLISH_TASK_CUSTOM_FIELDS_SHADOW and PUBSCHEMA.MSP_PUBLISH_ASSN_CUSTOM_FIELDS_SHADOW";
}
