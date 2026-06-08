using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031D2 RID: 12754
	[TargetSchemaVersion("16.0.13.0")]
	internal class EnsureHybridTimerServiceJobs : SPFarmAction
	{
		// Token: 0x17009D48 RID: 40264
		// (get) Token: 0x0601E72F RID: 124719 RVA: 0x00A7CD0E File Offset: 0x00A7AF0E
		public override string Description
		{
			get
			{
				return "Ensure farm level hybrid timer job has been created.";
			}
		}

		// Token: 0x0601E730 RID: 124720 RVA: 0x00A7CD15 File Offset: 0x00A7AF15
		public override void Upgrade()
		{
			if (!SPGlobal.IsSPO)
			{
				base.Farm.TimerService.EnsureDefaultJobs();
			}
		}
	}
}
