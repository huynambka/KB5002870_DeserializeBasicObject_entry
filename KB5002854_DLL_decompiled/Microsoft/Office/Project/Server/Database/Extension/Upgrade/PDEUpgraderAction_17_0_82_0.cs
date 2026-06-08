using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.82.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_82_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Updating MSP_ProjQ_Cancel_Correlation to not mark skipped jobs as cancelled";
}
