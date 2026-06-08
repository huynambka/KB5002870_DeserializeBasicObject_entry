using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032A8 RID: 12968
	[TargetSchemaVersion("16.0.27.0")]
	internal class CreateSPCleanupLimitedPermsJob : SPWebApplicationAction
	{
		// Token: 0x17009E39 RID: 40505
		// (get) Token: 0x0601EA24 RID: 125476 RVA: 0x00A88FD7 File Offset: 0x00A871D7
		public override string Description
		{
			get
			{
				return "Create SPCleanupLimitedPerms timer job.";
			}
		}

		// Token: 0x0601EA25 RID: 125477 RVA: 0x00A88FE0 File Offset: 0x00A871E0
		public override void Upgrade()
		{
			SPCleanupLimitedPermsJobDefinition spcleanupLimitedPermsJobDefinition = base.WssWebApplication.JobDefinitions.GetValue<SPCleanupLimitedPermsJobDefinition>("job-cleanup-limited-perms");
			if (spcleanupLimitedPermsJobDefinition == null)
			{
				spcleanupLimitedPermsJobDefinition = new SPCleanupLimitedPermsJobDefinition("job-cleanup-limited-perms", base.WssWebApplication);
			}
			spcleanupLimitedPermsJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00");
			spcleanupLimitedPermsJobDefinition.FetchLimit = 5000L;
			spcleanupLimitedPermsJobDefinition.Update();
		}
	}
}
