using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.261.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_261_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Change security export sproc to account for global permissions and categories inherited via group associations";
}
