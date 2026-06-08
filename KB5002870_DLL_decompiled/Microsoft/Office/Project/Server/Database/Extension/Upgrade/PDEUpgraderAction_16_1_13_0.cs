using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.13.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_13_0 : PDEUpgraderAction
{
	public override string Description => "Delete objects created by provisioning outside of DBDepot";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_13_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
