using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.153.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_153_0 : PDEUpgraderAction
{
	public override string Description => "Timephased reporting ODATA enhancements.";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_153_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
