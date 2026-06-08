using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.228.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_228_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Create reporting user data related sprocs.";
}
