using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.141.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_141_0 : PDEUpgraderAction
{
	public override string Description => "Add constraints at (pub) database level to avoid data corruption.";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_141_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
