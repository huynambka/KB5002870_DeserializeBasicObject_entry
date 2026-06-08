using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031B2 RID: 12722
	internal abstract class SPContentDatabaseAction2 : SPDatabaseWssAction
	{
		// Token: 0x17009D1C RID: 40220
		// (get) Token: 0x0601E6BA RID: 124602 RVA: 0x00A7A260 File Offset: 0x00A78460
		public SPContentDatabase ContentDatabase
		{
			get
			{
				return base.UpgradableObject as SPContentDatabase;
			}
		}

		// Token: 0x17009D1D RID: 40221
		// (get) Token: 0x0601E6BB RID: 124603 RVA: 0x00A7A270 File Offset: 0x00A78470
		public SPWebApplication WebApplication
		{
			get
			{
				SPContentDatabase spcontentDatabase = base.UpgradableObject as SPContentDatabase;
				if (spcontentDatabase.WebApplication != null)
				{
					return spcontentDatabase.WebApplication;
				}
				return spcontentDatabase.UpgradeContext[typeof(SPWebApplication)] as SPWebApplication;
			}
		}
	}
}
