using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.251.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_251_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove multiple parent rows for resource custom fields";
}
