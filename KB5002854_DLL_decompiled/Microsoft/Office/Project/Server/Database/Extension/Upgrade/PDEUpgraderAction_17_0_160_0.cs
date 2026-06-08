using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.160.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_160_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add MSP_RES_CUSTOM_FIELD_VALUES_RBS_VIEW and use it from security sql queries";
}
