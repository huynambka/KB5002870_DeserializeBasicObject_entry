using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.188.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_188_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Delete proposed and committed Engagement segments when Published version of project is deleted";
}
