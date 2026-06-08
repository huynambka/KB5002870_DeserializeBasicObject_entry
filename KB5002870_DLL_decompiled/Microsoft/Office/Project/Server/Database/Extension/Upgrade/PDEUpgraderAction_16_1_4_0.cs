using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.4.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_4_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Deny Select, Update, Insert and Delete permissionson on partitioned tables.";
}
