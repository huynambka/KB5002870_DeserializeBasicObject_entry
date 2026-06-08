using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.63.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_63_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix perf of publishing routines deleting custom field values";
}
