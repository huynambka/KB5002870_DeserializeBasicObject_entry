using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003303 RID: 13059
	internal abstract class SPUsageDatabaseAction : SPDatabaseWssAction
	{
		// Token: 0x17009EA0 RID: 40608
		// (get) Token: 0x0601EB2B RID: 125739 RVA: 0x00A8BAA7 File Offset: 0x00A89CA7
		protected SPUsageDatabase UsageDatabase
		{
			get
			{
				return base.UpgradableObject as SPUsageDatabase;
			}
		}
	}
}
