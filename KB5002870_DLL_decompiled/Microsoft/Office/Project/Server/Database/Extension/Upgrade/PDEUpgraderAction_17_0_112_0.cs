using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.112.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_112_0 : PDEUpgraderAction
{
	public override string Description => "Add ENTITY_LINK_LABEL column to MSP_ENTITY_LINKS table to support storing a description or title for entity links.";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_112_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
