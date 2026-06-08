using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.105.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_105_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add Health Checks from AXA - Add sproc MSP_MissingTaskFromTransaction";
}
