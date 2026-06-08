using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.170.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_170_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Graduate flights ProjectServer_CalculateTaskWorkCostInCode and ProjectServer_CalculateTaskWorkCostOnPublish";
}
