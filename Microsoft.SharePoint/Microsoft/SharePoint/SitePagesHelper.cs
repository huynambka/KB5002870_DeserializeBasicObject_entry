using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020015C5 RID: 5573
	internal static class SitePagesHelper
	{
		// Token: 0x0600E3AF RID: 58287 RVA: 0x00598508 File Offset: 0x00596708
		public static bool IsSitePagesEnabledOnSiteSubscription(this SPSiteSubscription subscription)
		{
			bool flag = true;
			bool flag2;
			if (subscription != null && SPSiteSubscriptionPropertyHelper.GetSiteSubscriptionProperty(subscription, "SitePagesEnabled", out flag2, new bool?(true)))
			{
				flag = flag2;
			}
			return flag;
		}

		// Token: 0x0600E3B0 RID: 58288 RVA: 0x00598532 File Offset: 0x00596732
		public static void SetSitePagesEnabledOnSiteSubscription(this SPSiteSubscription siteSubscription, bool sitePagesEnabled)
		{
			SPSiteSubscriptionPropertyHelper.SetSiteSubscriptionProperty(siteSubscription, "SitePagesEnabled", sitePagesEnabled);
		}

		// Token: 0x0600E3B1 RID: 58289 RVA: 0x00598540 File Offset: 0x00596740
		public static bool IsFilePickerExternalImageSearchEnabledOnSiteSubscription(this SPSiteSubscription subscription)
		{
			bool flag = true;
			bool flag2;
			if (subscription != null && SPSiteSubscriptionPropertyHelper.GetSiteSubscriptionProperty(subscription, "FilePickerExternalImageSearchEnabled", out flag2, new bool?(true)))
			{
				flag = flag2;
			}
			return flag;
		}

		// Token: 0x0600E3B2 RID: 58290 RVA: 0x0059856A File Offset: 0x0059676A
		public static void SetFilePickerExternalImageSearchEnabledOnSiteSubscription(this SPSiteSubscription siteSubscription, bool externalImageSearchEnabled)
		{
			SPSiteSubscriptionPropertyHelper.SetSiteSubscriptionProperty(siteSubscription, "FilePickerExternalImageSearchEnabled", externalImageSearchEnabled);
		}

		// Token: 0x04008F45 RID: 36677
		public const string SitePagesEnabledPropertyName = "SitePagesEnabled";

		// Token: 0x04008F46 RID: 36678
		public const string FilePickerExternalImageSearchEnabledPropertyName = "FilePickerExternalImageSearchEnabled";
	}
}
