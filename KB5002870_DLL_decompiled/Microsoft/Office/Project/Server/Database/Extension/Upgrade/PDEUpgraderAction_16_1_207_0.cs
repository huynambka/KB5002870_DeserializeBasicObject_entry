using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.207.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_207_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Adding a sproc to read timesheet transactions using a tvp";
}
