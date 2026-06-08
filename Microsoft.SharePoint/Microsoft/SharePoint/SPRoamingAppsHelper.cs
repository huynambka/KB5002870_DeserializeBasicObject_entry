using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020015C7 RID: 5575
	internal static class SPRoamingAppsHelper
	{
		// Token: 0x0600E3B8 RID: 58296 RVA: 0x00598620 File Offset: 0x00596820
		public static bool IsRoamingAppsEnabledOnSiteSubscription(SPSiteSubscription subscription)
		{
			bool flag = true;
			bool flag2;
			if (subscription != null && SPSiteSubscriptionPropertyHelper.GetSiteSubscriptionProperty(subscription, "RoamApps", out flag2, null))
			{
				flag = flag2;
			}
			return flag;
		}

		// Token: 0x0600E3B9 RID: 58297 RVA: 0x0059864D File Offset: 0x0059684D
		public static void SetRoamingAppsEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, bool roamingAppsEnabled)
		{
			SPSiteSubscriptionPropertyHelper.SetSiteSubscriptionProperty(siteSubscription, "RoamApps", roamingAppsEnabled);
		}

		// Token: 0x04008F4D RID: 36685
		internal const string RoamingAppsEnabledPropertyName = "RoamApps";
	}
}
