using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.12.0")]
internal class UpgradeImmediateAlertsJobFrequency : SPWebApplicationAction
{
	public override string Description => "Updates the Immediate Alerts Job Frequency to 1 minute.";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		SPImmediateAlertsJobDefinition value = wssWebApplication.JobDefinitions.GetValue<SPImmediateAlertsJobDefinition>("job-immediate-alerts");
		if (value != null)
		{
			string recurrenceValue = "every 1 minutes between 0 and 59";
			value.Schedule = SPSchedule.FromString(recurrenceValue);
			value.Update(ensure: true);
		}
	}
}
