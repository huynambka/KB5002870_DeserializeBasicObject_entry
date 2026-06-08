using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.217.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_217_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add sprocs to export resource data information for a user";
}
