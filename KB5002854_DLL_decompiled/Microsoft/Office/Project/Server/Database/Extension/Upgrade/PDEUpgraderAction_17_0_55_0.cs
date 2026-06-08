using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.55.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_55_0 : PDEUpgraderAction
{
	public override string Description => "Add Audit table MSP_WEB_ADMIN_AUDIT and MSP_ADMIN_AddWebAdminSettingsAuditEntry sproc to insert into the table for selected settings in MSP_WEB_ADMIN";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_55_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
