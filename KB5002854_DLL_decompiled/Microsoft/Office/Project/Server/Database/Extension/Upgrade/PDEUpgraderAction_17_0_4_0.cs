using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.4.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_4_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update the Resource delete sproc to delete security group members last";
}
