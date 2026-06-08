using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.181.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_181_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add diag views for clustered index views";
}
