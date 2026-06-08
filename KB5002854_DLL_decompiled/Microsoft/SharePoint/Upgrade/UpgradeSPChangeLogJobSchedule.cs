using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.19.0")]
internal class UpgradeSPChangeLogJobSchedule : SPWebApplicationAction
{
	public override string Description => "Upgrade SPChangeLogJob Schedule to daily.";

	public override void Upgrade()
	{
		if (!SPGlobal.IsSPO)
		{
			SPChangeLogJobDefinition value = base.WssWebApplication.JobDefinitions.GetValue<SPChangeLogJobDefinition>("job-change-log-expiration");
			if (value != null)
			{
				string recurrenceValue = "daily between 22:00:00 and 06:00:00";
				value.Schedule = SPSchedule.FromString(recurrenceValue);
				value.Update();
			}
		}
	}
}
