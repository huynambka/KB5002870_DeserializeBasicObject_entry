using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.223.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_223_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix committed data for rejected engagements";
}
