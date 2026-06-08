using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.35.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_35_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_RESTORE_CUSTOM_FIELDS_TABLES";
}
