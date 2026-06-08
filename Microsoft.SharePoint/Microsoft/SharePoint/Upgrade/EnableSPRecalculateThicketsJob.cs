using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200329B RID: 12955
	[TargetSchemaVersion("16.0.14.0")]
	internal class EnableSPRecalculateThicketsJob : SPWebApplicationAction
	{
		// Token: 0x17009E2C RID: 40492
		// (get) Token: 0x0601E9FD RID: 125437 RVA: 0x00A88D29 File Offset: 0x00A86F29
		public override string Description
		{
			get
			{
				return "Enable SPRecalculateThicketsJob timer job.";
			}
		}

		// Token: 0x0601E9FE RID: 125438 RVA: 0x00A88D30 File Offset: 0x00A86F30
		public override void Upgrade()
		{
			SPRecalculateThicketsJobDefinition sprecalculateThicketsJobDefinition = base.WssWebApplication.JobDefinitions.GetValue<SPRecalculateThicketsJobDefinition>("job-recalc-thickets");
			if (sprecalculateThicketsJobDefinition == null)
			{
				sprecalculateThicketsJobDefinition = new SPRecalculateThicketsJobDefinition("job-recalc-thickets", base.WssWebApplication);
			}
			sprecalculateThicketsJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00");
			sprecalculateThicketsJobDefinition.IsDisabled = false;
			sprecalculateThicketsJobDefinition.FetchLimit = 25L;
			sprecalculateThicketsJobDefinition.Update();
		}
	}
}
