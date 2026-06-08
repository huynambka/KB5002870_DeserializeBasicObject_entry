using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.235.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_235_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Adding a sproc to return only engagements metadata, without segments and comments";
}
