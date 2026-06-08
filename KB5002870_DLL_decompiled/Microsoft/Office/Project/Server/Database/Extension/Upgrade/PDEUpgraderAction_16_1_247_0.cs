using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.247.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_247_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fixing conflicts in scenario of rejecting an engagement with an inactive resource";
}
