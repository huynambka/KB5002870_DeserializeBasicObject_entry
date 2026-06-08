using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.220.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_220_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix sproc used to delete assignments saved on publish";
}
