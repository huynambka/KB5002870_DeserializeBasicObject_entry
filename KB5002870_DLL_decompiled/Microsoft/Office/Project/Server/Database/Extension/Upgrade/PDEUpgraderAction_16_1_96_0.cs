using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.96.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_96_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add Project Engagement View";
}
