using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.104.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_104_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Offloading some calculations for TaskByDay table from SQL to C#";
}
