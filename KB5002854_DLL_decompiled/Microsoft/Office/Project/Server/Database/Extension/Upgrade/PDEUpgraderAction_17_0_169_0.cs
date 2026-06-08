using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.169.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_169_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add some multi-column statistics to custom field tables.";
}
