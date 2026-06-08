using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032A3 RID: 12963
	[TargetSchemaVersion("16.0.22.0")]
	internal class CreateSPRepairThicketsJob : SPWebApplicationAction
	{
		// Token: 0x17009E34 RID: 40500
		// (get) Token: 0x0601EA15 RID: 125461 RVA: 0x00A88ED6 File Offset: 0x00A870D6
		public override string Description
		{
			get
			{
				return "Create SPRepairThicketsJob timer job.";
			}
		}

		// Token: 0x0601EA16 RID: 125462 RVA: 0x00A88EE0 File Offset: 0x00A870E0
		public override void Upgrade()
		{
			SPRepairThicketsJobDefinition sprepairThicketsJobDefinition = base.WssWebApplication.JobDefinitions.GetValue<SPRepairThicketsJobDefinition>("job-repair-thickets");
			if (sprepairThicketsJobDefinition == null)
			{
				sprepairThicketsJobDefinition = new SPRepairThicketsJobDefinition("job-repair-thickets", base.WssWebApplication);
			}
			sprepairThicketsJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00");
			sprepairThicketsJobDefinition.FetchLimit = 100000L;
			sprepairThicketsJobDefinition.Update();
		}
	}
}
