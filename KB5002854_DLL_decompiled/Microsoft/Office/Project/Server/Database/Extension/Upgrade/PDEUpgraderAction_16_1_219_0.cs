using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.219.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_219_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove commited data for engagements in proposed state";
}
