using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.192.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_192_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add bulk text converter initialization support";
}
