using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.289.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_289_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove the unused column from the sproc";
}
