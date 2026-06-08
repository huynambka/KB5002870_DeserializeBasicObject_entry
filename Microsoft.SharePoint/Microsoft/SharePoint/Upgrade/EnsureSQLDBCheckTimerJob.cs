using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031E2 RID: 12770
	[TargetSchemaVersion("16.0.26.3")]
	internal class EnsureSQLDBCheckTimerJob : SPFarmAction
	{
		// Token: 0x17009D5C RID: 40284
		// (get) Token: 0x0601E765 RID: 124773 RVA: 0x00A7D75F File Offset: 0x00A7B95F
		public override string Description
		{
			get
			{
				return "Ensure farm level default timer jobs (job-SQLDBCheckTimerJob) have been created.";
			}
		}

		// Token: 0x0601E766 RID: 124774 RVA: 0x00A7D766 File Offset: 0x00A7B966
		public override void Upgrade()
		{
			base.Farm.TimerService.EnsureDefaultJobs();
		}
	}
}
