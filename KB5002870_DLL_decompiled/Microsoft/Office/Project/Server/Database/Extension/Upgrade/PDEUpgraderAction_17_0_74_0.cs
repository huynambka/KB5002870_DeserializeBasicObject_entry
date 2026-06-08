using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.74.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_74_0 : PDEUpgraderAction
{
	public override string Description => "Add MSP_ENTITY_LINKS table and sprocs, the backend work for API to support integration with Groups";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_74_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
