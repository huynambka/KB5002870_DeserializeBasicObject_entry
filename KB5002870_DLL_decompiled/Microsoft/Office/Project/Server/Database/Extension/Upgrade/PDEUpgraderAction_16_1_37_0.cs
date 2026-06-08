using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.37.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_37_0 : PDEUpgraderAction
{
	public override string Description => "Update WSS Transfer Metadata List tables with nvarchar instead of ntext";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_37_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
