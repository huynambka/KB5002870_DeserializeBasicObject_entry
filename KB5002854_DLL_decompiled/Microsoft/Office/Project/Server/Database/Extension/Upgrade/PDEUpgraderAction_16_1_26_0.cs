using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.26.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_26_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Deletes a test sproc which verifies that a PWA instance has been deleted.";
}
