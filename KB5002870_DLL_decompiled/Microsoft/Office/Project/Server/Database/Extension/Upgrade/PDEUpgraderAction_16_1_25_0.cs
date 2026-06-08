using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.25.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_25_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add a sproc which deletes a PWA instance.";
}
