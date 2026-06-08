using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003295 RID: 12949
	[TargetSchemaVersion("16.0.8.0")]
	internal class FixFileDataSchedule2 : SPWebApplicationAction
	{
		// Token: 0x17009E26 RID: 40486
		// (get) Token: 0x0601E9EB RID: 125419 RVA: 0x00A88B21 File Offset: 0x00A86D21
		public override string Description
		{
			get
			{
				return "Adjust timer job schedule of file data cleanup job.";
			}
		}

		// Token: 0x0601E9EC RID: 125420 RVA: 0x00A88B28 File Offset: 0x00A86D28
		public override void Upgrade()
		{
			SPFileFragmentsTableCleanupJobDefinition value = base.WssWebApplication.JobDefinitions.GetValue<SPFileFragmentsTableCleanupJobDefinition>("job-filefragments-cleanup");
			if (value != null)
			{
				value.FetchLimit = 1000L;
				value.Schedule = SPSchedule.FromString("every 15 minutes between 0 and 59");
				value.Update();
			}
		}
	}
}
