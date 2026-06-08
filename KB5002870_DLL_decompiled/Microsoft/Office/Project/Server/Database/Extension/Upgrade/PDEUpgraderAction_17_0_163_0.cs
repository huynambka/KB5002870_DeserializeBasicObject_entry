using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.163.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_163_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add MSP_LOOKUP_TABLE_STRUCTURES_RBS_VIEW and use it from security sql queries";
}
