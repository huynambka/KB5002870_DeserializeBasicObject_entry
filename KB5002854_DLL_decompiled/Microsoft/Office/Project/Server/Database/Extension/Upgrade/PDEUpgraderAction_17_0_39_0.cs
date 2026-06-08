using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.39.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_39_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Enable incremantal user sync on project publish";
}
