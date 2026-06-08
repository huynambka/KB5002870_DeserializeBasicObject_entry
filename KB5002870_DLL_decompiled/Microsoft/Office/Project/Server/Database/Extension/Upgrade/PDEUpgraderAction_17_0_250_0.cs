using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.250.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_250_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Check if there are projects where the wss items (issues, risks, deliverables, documents) have not been properly back-filled";
}
