using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003296 RID: 12950
	[TargetSchemaVersion("16.0.9.0")]
	internal class EnableFixSiteStorageMetricsJob : SPWebApplicationAction
	{
		// Token: 0x17009E27 RID: 40487
		// (get) Token: 0x0601E9EE RID: 125422 RVA: 0x00A88B7E File Offset: 0x00A86D7E
		public override string Description
		{
			get
			{
				return "Enable SPFixSiteStorageMetricsJobDefinition timer job.";
			}
		}

		// Token: 0x0601E9EF RID: 125423 RVA: 0x00A88B88 File Offset: 0x00A86D88
		public override void Upgrade()
		{
			SPFixSiteStorageMetricsJobDefinition spfixSiteStorageMetricsJobDefinition = base.WssWebApplication.JobDefinitions.GetValue<SPFixSiteStorageMetricsJobDefinition>("job-fix-site-storage-metrics");
			if (spfixSiteStorageMetricsJobDefinition == null)
			{
				spfixSiteStorageMetricsJobDefinition = new SPFixSiteStorageMetricsJobDefinition("job-fix-site-storage-metrics", base.WssWebApplication);
			}
			spfixSiteStorageMetricsJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
			spfixSiteStorageMetricsJobDefinition.IsDisabled = false;
			spfixSiteStorageMetricsJobDefinition.FetchLimit = 25L;
			spfixSiteStorageMetricsJobDefinition.Update();
		}
	}
}
