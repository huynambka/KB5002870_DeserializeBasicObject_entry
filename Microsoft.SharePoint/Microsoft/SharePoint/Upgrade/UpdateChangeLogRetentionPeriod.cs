using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003291 RID: 12945
	[TargetSchemaVersion("16.0.4.0")]
	internal class UpdateChangeLogRetentionPeriod : SPWebApplicationAction
	{
		// Token: 0x17009E22 RID: 40482
		// (get) Token: 0x0601E9DF RID: 125407 RVA: 0x00A88980 File Offset: 0x00A86B80
		public override string Description
		{
			get
			{
				return "Update the change log retention period from 120 days to 60 days";
			}
		}

		// Token: 0x0601E9E0 RID: 125408 RVA: 0x00A88988 File Offset: 0x00A86B88
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			if (wssWebApplication.ChangeLogRetentionPeriod.Days == 120)
			{
				wssWebApplication.ChangeLogRetentionPeriod = new TimeSpan(60, 0, 0, 0);
				wssWebApplication.Update();
			}
		}
	}
}
