using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.196.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_196_0 : PDEUpgraderAction
{
	public override string Description => "Timephased reporting enhancements - Fix existing FiscalPeriod Uids in TimeByDay Table";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_196_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
