using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.1.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_1_0 : PDEUpgraderAction
{
	public override string Description => "Fix index size limitation error by reducing field size of ENCODED_CLAIM";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_1_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
