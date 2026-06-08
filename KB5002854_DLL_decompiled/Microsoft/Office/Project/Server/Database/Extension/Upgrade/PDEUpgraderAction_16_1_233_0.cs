using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.233.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_233_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fixing WssIssue table name error in MSP_Epm_GenerateSqlQueryDynamicViews";
}
