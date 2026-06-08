using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.212.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_212_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Adding a sproc to return mod dates of project baseline, change the mod_date to be stored in UTC.";
}
