using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.189.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_189_0 : PDEUpgraderAction
{
	public override string Description => "Reduce deadlocks due to MSP_ProjQ_Auto_Release_Rendezvous_Message";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_189_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
