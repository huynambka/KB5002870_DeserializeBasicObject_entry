using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.204.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_204_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Return the project owner name and Guid from GetBasicProjectInfo";
}
