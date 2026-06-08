using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.174.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_174_0 : PDEUpgraderAction
{
	public override string Description => "Reorder primary key for Backend Containers table";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_174_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
