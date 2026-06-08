using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.245.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_245_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Stop using segment finish date in engagement view";
}
