using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.128.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_128_0 : PDEUpgraderAction
{
	public override string Description => "Add index with included columns for Project Center FilterDal queries";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_128_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
