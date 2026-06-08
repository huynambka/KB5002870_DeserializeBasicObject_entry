using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.244.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_244_0 : EmptyDatabaseUpgrader
{
	public override string Description => "New sproc to export statusing data from pub store ";
}
