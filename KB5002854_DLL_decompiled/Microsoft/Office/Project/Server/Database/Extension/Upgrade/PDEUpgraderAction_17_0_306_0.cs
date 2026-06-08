using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.306.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_306_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Added new spproc to read basic project info for all the project for a particular type with nolock pattern sql query";
}
