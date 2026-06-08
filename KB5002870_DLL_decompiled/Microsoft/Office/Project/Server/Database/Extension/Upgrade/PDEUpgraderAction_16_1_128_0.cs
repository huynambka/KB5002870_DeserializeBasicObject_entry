using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.128.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_128_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Added procedure to get all work resources.  Also making several procedures batch-able.";
}
