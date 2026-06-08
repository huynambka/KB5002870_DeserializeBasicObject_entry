using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.196.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_196_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update the sproc for getting read_core_data_for_project to return RES_REQUIRES_ENGAGEMENTS";
}
