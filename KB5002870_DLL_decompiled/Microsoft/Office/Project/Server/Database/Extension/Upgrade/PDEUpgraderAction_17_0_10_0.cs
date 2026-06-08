using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.10.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_10_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add Sproc to Update the PROJ_IDENTIFIER";
}
