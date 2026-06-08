using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.288.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_288_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Modify the stored procedure to return more data for resources information like resource names and resource email";
}
