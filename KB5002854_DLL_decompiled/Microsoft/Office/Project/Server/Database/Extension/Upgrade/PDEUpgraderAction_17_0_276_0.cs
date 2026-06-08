using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.276.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_276_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add missing stats from security tables to optimize the auth user sproc";
}
