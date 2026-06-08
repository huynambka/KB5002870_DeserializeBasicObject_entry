using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.177.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_177_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update GetResourceWorkForProject and ensure it has the correct Dal name.";
}
