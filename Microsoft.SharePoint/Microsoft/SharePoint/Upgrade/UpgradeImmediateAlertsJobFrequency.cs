using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003299 RID: 12953
	[TargetSchemaVersion("16.0.12.0")]
	internal class UpgradeImmediateAlertsJobFrequency : SPWebApplicationAction
	{
		// Token: 0x17009E2A RID: 40490
		// (get) Token: 0x0601E9F7 RID: 125431 RVA: 0x00A88C15 File Offset: 0x00A86E15
		public override string Description
		{
			get
			{
				return "Updates the Immediate Alerts Job Frequency to 1 minute.";
			}
		}

		// Token: 0x0601E9F8 RID: 125432 RVA: 0x00A88C1C File Offset: 0x00A86E1C
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			SPImmediateAlertsJobDefinition value = wssWebApplication.JobDefinitions.GetValue<SPImmediateAlertsJobDefinition>("job-immediate-alerts");
			if (value != null)
			{
				string text = "every 1 minutes between 0 and 59";
				value.Schedule = SPSchedule.FromString(text);
				value.Update(true);
			}
		}
	}
}
