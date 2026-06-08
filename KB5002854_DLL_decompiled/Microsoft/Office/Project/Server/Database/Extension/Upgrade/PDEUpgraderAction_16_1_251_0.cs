using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.251.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_251_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fixing table name error in MSP_Epm_GenerateSqlDepartmentalQueryFilter";
}
