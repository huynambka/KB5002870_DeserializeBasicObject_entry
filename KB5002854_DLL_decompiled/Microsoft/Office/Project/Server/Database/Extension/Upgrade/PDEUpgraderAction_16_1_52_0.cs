using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.52.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_52_0 : PDEUpgraderAction
{
	public override string Description => "Increase the custom URL column for the site map table";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_52_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
