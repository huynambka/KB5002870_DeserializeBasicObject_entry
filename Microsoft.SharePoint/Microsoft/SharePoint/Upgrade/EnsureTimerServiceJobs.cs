using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031BD RID: 12733
	[TargetSchemaVersion("4.0.1.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
	internal class EnsureTimerServiceJobs : SPFarmAction
	{
		// Token: 0x17009D29 RID: 40233
		// (get) Token: 0x0601E6E4 RID: 124644 RVA: 0x00A7B33C File Offset: 0x00A7953C
		public override string Description
		{
			get
			{
				return "Ensure farm level default SharePoint Foundation timer jobs have been created.";
			}
		}

		// Token: 0x0601E6E5 RID: 124645 RVA: 0x00A7B343 File Offset: 0x00A79543
		public override void Upgrade()
		{
			base.Farm.TimerService.EnsureDefaultJobs();
		}
	}
}
