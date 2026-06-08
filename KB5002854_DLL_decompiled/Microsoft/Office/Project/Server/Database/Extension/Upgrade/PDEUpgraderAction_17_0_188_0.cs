using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.188.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_188_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Adding new sprocs to query null custom field value as deleted - fix for custom fields with graphical indicator";
}
