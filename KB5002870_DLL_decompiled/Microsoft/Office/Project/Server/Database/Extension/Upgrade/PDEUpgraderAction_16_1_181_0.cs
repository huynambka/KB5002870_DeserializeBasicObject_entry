using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.181.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_181_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Updating the Active Cache sproc to read two new additional columns: PROJ_UTILIZTION_TYPE and PROJ_UTILIZTION_DATE";
}
