using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.30.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_30_0 : PDEUpgraderAction
{
	public override string Description => "Convert table column types away from custom data types and obsolete data types";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_30_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
