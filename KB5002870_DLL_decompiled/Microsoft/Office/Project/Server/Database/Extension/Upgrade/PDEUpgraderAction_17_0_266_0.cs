using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.266.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_266_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Split reporting user timesheet and other smaller changes";
}
