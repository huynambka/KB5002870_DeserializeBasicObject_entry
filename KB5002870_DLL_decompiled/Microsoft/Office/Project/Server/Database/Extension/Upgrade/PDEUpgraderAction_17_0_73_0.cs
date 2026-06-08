using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.73.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_73_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add SPROCs for local custom fields and lookup tables";
}
