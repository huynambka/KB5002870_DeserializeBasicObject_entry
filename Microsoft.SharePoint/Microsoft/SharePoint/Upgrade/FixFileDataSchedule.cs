using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200328C RID: 12940
	[TargetSchemaVersion("15.0.9.0")]
	internal class FixFileDataSchedule : SPWebApplicationAction
	{
		// Token: 0x17009E1D RID: 40477
		// (get) Token: 0x0601E9D0 RID: 125392 RVA: 0x00A887CE File Offset: 0x00A869CE
		public override string Description
		{
			get
			{
				return "Adjust timer job schedule of file data cleanup job.";
			}
		}

		// Token: 0x0601E9D1 RID: 125393 RVA: 0x00A887D8 File Offset: 0x00A869D8
		public override void Upgrade()
		{
			SPFileFragmentsTableCleanupJobDefinition value = base.WssWebApplication.JobDefinitions.GetValue<SPFileFragmentsTableCleanupJobDefinition>("job-filefragments-cleanup");
			if (value != null && value.Schedule.Equals(SPSchedule.FromString("weekly at sun 00:00:00")))
			{
				value.Schedule = SPSchedule.FromString("daily between 1:00:00 and 1:30:00");
				value.Update();
			}
		}
	}
}
