using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.23.0")]
internal class UpgradeSPRecycleBinCleanupJobSchedule : SPWebApplicationAction
{
	public override string Description => "Upgrade SPRecycleBinCleanupJob Schedule to daily.";

	public override void Upgrade()
	{
		if (!SPGlobal.IsSPO)
		{
			SPRecycleBinCleanupJobDefinition value = base.WssWebApplication.JobDefinitions.GetValue<SPRecycleBinCleanupJobDefinition>("job-recycle-bin-cleanup");
			if (value != null)
			{
				string recurrenceValue = "daily at 00:00:00";
				value.Schedule = SPSchedule.FromString(recurrenceValue);
				value.Update();
			}
		}
	}
}
