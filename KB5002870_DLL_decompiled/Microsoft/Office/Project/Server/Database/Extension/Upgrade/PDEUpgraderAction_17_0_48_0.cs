using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.48.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_48_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Delete a sproc to return mod dates of project baseline, change the mod_date to be stored in UTC.";
}
