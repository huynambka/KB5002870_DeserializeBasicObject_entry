using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003301 RID: 13057
	[TargetSchemaVersion("16.0.1.1")]
	internal class InitialSiteMapDatabaseAction : SPTimerServiceDatabaseAction
	{
		// Token: 0x17009E9F RID: 40607
		// (get) Token: 0x0601EB27 RID: 125735 RVA: 0x00A8BA8E File Offset: 0x00A89C8E
		public override string Description
		{
			get
			{
				return "Placeholder upgrade action for TimerService Database (no actual operation is performed).";
			}
		}

		// Token: 0x0601EB28 RID: 125736 RVA: 0x00A8BA95 File Offset: 0x00A89C95
		public override void Upgrade()
		{
		}
	}
}
