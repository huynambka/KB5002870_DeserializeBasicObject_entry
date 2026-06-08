using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.43.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_43_0 : PDEUpgraderAction
{
	public override string Description => "Add New Project Online Page to Site Map";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_43_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
