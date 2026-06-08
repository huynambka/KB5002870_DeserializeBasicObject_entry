using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.244.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_244_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add WITH (NOLOCK) to diag view creation";
}
