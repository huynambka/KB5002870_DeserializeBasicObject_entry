using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.164.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_164_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add manual statistics to custom field tables.";
}
