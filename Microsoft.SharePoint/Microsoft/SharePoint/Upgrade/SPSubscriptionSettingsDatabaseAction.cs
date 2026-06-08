using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032FA RID: 13050
	internal abstract class SPSubscriptionSettingsDatabaseAction : SPDatabaseWssAction
	{
		// Token: 0x17009E99 RID: 40601
		// (get) Token: 0x0601EB15 RID: 125717 RVA: 0x00A8B87F File Offset: 0x00A89A7F
		protected SPSubscriptionSettingsDatabase SubscriptionSettingsDatabase
		{
			get
			{
				return base.UpgradableObject as SPSubscriptionSettingsDatabase;
			}
		}
	}
}
