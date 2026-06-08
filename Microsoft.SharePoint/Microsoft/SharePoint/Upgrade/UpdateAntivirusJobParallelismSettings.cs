using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003292 RID: 12946
	[TargetSchemaVersion("16.0.5.0")]
	internal class UpdateAntivirusJobParallelismSettings : SPWebApplicationAction
	{
		// Token: 0x17009E23 RID: 40483
		// (get) Token: 0x0601E9E2 RID: 125410 RVA: 0x00A889CC File Offset: 0x00A86BCC
		public override string Description
		{
			get
			{
				return "Updates the parallelism related setting of incremental antivirus scanning job";
			}
		}

		// Token: 0x0601E9E3 RID: 125411 RVA: 0x00A889D4 File Offset: 0x00A86BD4
		public override void Upgrade()
		{
			if (!SPGlobal.IsSPO)
			{
				return;
			}
			IEnumerable<string> jobNames = SPMultiInstanceJobDBSelector<SPAntivirusScanningChangeJob>.GetJobNames("job-antivirus-scanchange", 1);
			SPWebApplication wssWebApplication = base.WssWebApplication;
			foreach (string text in jobNames)
			{
				SPAntivirusScanningChangeJob value = wssWebApplication.JobDefinitions.GetValue<SPAntivirusScanningChangeJob>(text);
				if (value != null)
				{
					base.Log.DebugTag(8935429U, "Begin updating " + text);
					bool flag;
					SPSchedule spschedule;
					int num;
					value.GetSettings(out flag, out spschedule, out num);
					value.IsDisabled = flag;
					value.Schedule = spschedule;
					value.JobRunTime = num;
					value.Update();
					base.Log.DebugTag(8935430U, "End updating " + text);
				}
			}
		}
	}
}
