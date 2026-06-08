using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.248.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_248_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove duplicate custom field values for Project Resources";
}
