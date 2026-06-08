using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.239.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_239_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Include both assignment and admin work in TS for capacity planning availability";
}
