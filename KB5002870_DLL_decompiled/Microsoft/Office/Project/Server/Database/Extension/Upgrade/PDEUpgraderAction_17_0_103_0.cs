using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.103.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_103_0 : PDEUpgraderAction
{
	public override string Description => "Add ULS correlation to queue group tables";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_103_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
