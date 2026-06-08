using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.176.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_176_0 : PDEUpgraderAction
{
	public override string Description => "Relax constraint in reminder definition table in order to add a reminder row with a new type, and add PUBSCHEMA.MSP_ENGAGEMENT_MANAGERS table";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_176_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
