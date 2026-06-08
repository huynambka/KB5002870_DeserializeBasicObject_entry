using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.11.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_11_0 : EmptyDatabaseUpgrader
{
	public override string Description => "update MSP_PUBLISH_ASSN_CUSTOM_FIELDS_SAVE_DELETES sproc";
}
