using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.190.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_190_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Include only timesheet Admin work for capacity planning availability";
}
