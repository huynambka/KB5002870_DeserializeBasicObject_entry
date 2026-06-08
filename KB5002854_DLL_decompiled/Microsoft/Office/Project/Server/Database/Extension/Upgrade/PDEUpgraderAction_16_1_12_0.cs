using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.12.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_12_0 : PDEUpgraderAction
{
	public override string Description => "Move loc table out of dblocalizedstrings.cs and into DBDepot";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_12_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
