using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003300 RID: 13056
	internal abstract class SPTimerServiceDatabaseAction : SPDatabaseWssAction
	{
		// Token: 0x17009E9E RID: 40606
		// (get) Token: 0x0601EB25 RID: 125733 RVA: 0x00A8BA79 File Offset: 0x00A89C79
		protected SPTimerServiceDatabase TimerServiceDatabase
		{
			get
			{
				return base.UpgradableObject as SPTimerServiceDatabase;
			}
		}
	}
}
