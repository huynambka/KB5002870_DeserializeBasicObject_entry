using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.234.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_234_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Export issues, risks, deliverables, documents information";
}
