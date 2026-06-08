using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032A0 RID: 12960
	[TargetSchemaVersion("16.0.19.0")]
	internal class UpgradeSPChangeLogJobSchedule : SPWebApplicationAction
	{
		// Token: 0x17009E31 RID: 40497
		// (get) Token: 0x0601EA0C RID: 125452 RVA: 0x00A88E58 File Offset: 0x00A87058
		public override string Description
		{
			get
			{
				return "Upgrade SPChangeLogJob Schedule to daily.";
			}
		}

		// Token: 0x0601EA0D RID: 125453 RVA: 0x00A88E60 File Offset: 0x00A87060
		public override void Upgrade()
		{
			if (SPGlobal.IsSPO)
			{
				return;
			}
			SPChangeLogJobDefinition value = base.WssWebApplication.JobDefinitions.GetValue<SPChangeLogJobDefinition>("job-change-log-expiration");
			if (value != null)
			{
				string text = "daily between 22:00:00 and 06:00:00";
				value.Schedule = SPSchedule.FromString(text);
				value.Update();
			}
		}
	}
}
