using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200327F RID: 12927
	[TargetSchemaVersion("4.0.11.0")]
	internal class AdjustTimerJobSchedules : SPWebApplicationAction
	{
		// Token: 0x17009E13 RID: 40467
		// (get) Token: 0x0601E9AC RID: 125356 RVA: 0x00A8811C File Offset: 0x00A8631C
		public override string Description
		{
			get
			{
				return "Adjust default timer job schedules of some expensive jobs to run less frequently.";
			}
		}

		// Token: 0x0601E9AD RID: 125357 RVA: 0x00A88124 File Offset: 0x00A86324
		public override void Upgrade()
		{
			SPDeadSiteDeleteJobDefinition value = base.WssWebApplication.JobDefinitions.GetValue<SPDeadSiteDeleteJobDefinition>("job-dead-site-delete");
			if (value != null && value.Schedule.Equals(SPSchedule.FromString("daily between 22:00:00 and 06:00:00")))
			{
				bool isDisabled = value.IsDisabled;
				value.Schedule = SPSchedule.FromString("weekly at sat 21:00:00");
				value.Update();
				value.IsDisabled = isDisabled;
				value.Update();
				base.WssWebApplication.UnusedSiteNotificationsBeforeDeletion = 4;
				base.WssWebApplication.Update();
			}
			SPDiskQuotaWarningJobDefinition value2 = base.WssWebApplication.JobDefinitions.GetValue<SPDiskQuotaWarningJobDefinition>("job-diskquota-warning");
			if (value2 != null && value2.Schedule.Equals(SPSchedule.FromString("daily between 22:00:00 and 06:00:00")))
			{
				bool isDisabled2 = value2.IsDisabled;
				value2.Schedule = SPSchedule.FromString("weekly at sat 22:00:00");
				value2.Update();
				value2.IsDisabled = isDisabled2;
				value2.Update();
			}
			SPChangeLogJobDefinition value3 = base.WssWebApplication.JobDefinitions.GetValue<SPChangeLogJobDefinition>("job-change-log-expiration");
			if (value3 != null && value3.Schedule.Equals(SPSchedule.FromString("daily between 22:00:00 and 06:00:00")))
			{
				bool isDisabled3 = value3.IsDisabled;
				value3.Schedule = SPSchedule.FromString("weekly at sat 23:00:00");
				value3.Update();
				value3.IsDisabled = isDisabled3;
				value3.Update();
			}
			SPRecycleBinCleanupJobDefinition value4 = base.WssWebApplication.JobDefinitions.GetValue<SPRecycleBinCleanupJobDefinition>("job-recycle-bin-cleanup");
			if (value4 != null && (value4.Schedule.Equals(SPSchedule.FromString("daily between 22:00:00 and 06:00:00")) || value4.Schedule.Equals(SPSchedule.FromString("monthly at 31 04:00:00"))))
			{
				bool isDisabled4 = value4.IsDisabled;
				value4.Schedule = SPSchedule.FromString("weekly at sun 00:00:00");
				value4.Update();
				value4.IsDisabled = isDisabled4;
				value4.Update();
			}
		}
	}
}
