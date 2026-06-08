using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.53.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_53_0 : PDEUpgraderAction
{
	public override string Description => "Add index to MSP_EpmTask table";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_53_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
