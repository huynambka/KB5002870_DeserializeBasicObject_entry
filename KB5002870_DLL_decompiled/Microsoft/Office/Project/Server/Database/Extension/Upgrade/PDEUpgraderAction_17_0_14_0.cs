using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.14.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_14_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Modify Capacity Planning assignment sproc to support both assignments and engagements";
}
