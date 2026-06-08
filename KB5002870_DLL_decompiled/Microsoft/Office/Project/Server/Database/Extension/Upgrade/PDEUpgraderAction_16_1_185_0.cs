using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.185.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_185_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Adding modified sprocs for Optimizer Engagment Analysis";
}
