using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.162.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_162_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove string manipulation from some stored procedures (part of a likely series)";
}
