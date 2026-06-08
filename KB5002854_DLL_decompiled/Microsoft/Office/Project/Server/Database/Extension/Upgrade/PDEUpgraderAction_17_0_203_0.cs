using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.203.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_203_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_Reminder_GetSelfSRReminderData to return requests which are still enabled to recieve notifications";
}
