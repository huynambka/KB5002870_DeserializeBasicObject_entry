using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.191.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_191_0 : PDEUpgraderAction
{
	public override string Description => "Add index to reduce deadlocks when a timeshet is saved";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_191_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
