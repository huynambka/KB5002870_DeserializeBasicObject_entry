using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x020015C6 RID: 5574
	public static class SPPointPublishingHelper
	{
		// Token: 0x0600E3B3 RID: 58291 RVA: 0x00598578 File Offset: 0x00596778
		public static string GetHubSiteUrlOnSiteSubscription(this SPSiteSubscription siteSubscription)
		{
			string text = string.Empty;
			if (siteSubscription == null)
			{
				SPPointPublishingHelper.LogErrorMessage("Site subscription for the current tenant does not exist.");
				return string.Empty;
			}
			string text2;
			if (SPSiteSubscriptionPropertyHelper.GetSiteSubscriptionProperty(siteSubscription, "PointPublishingHubSiteUrl", out text2))
			{
				text = text2;
			}
			return text;
		}

		// Token: 0x0600E3B4 RID: 58292 RVA: 0x005985B0 File Offset: 0x005967B0
		public static void SetHubSiteUrlOnSiteSubscription(this SPSiteSubscription siteSubscription, string pointPublishingHubSiteUrl)
		{
			if (siteSubscription == null)
			{
				return;
			}
			if (pointPublishingHubSiteUrl == null)
			{
				return;
			}
			SPSiteSubscriptionPropertyHelper.SetSiteSubscriptionPropertyOrThrow(siteSubscription, "PointPublishingHubSiteUrl", pointPublishingHubSiteUrl);
		}

		// Token: 0x0600E3B5 RID: 58293 RVA: 0x005985C6 File Offset: 0x005967C6
		internal static void LogErrorMessage(string message)
		{
			SPPointPublishingHelper.LogMessage(message, true);
		}

		// Token: 0x0600E3B6 RID: 58294 RVA: 0x005985CF File Offset: 0x005967CF
		internal static void LogMessage(string message, bool error = false)
		{
			ULS.SendTraceTag(6140427U, ULSCat.msoulscat_WSS_General, error ? ULSTraceLevel.Unexpected : ULSTraceLevel.Medium, message);
		}

		// Token: 0x04008F47 RID: 36679
		public const string HubSiteUrlPropertyName = "PointPublishingHubSiteUrl";

		// Token: 0x04008F48 RID: 36680
		public const string PointPublishingPersonalSiteTemplate = "POINTPUBLISHINGPERSONAL#0";

		// Token: 0x04008F49 RID: 36681
		public const string PointPublishingPersonalBlogsSiteTemplate = "POINTPUBLISHINGPERSONAL#1";

		// Token: 0x04008F4A RID: 36682
		public const string RelativePathPrefix = "portals";

		// Token: 0x04008F4B RID: 36683
		public static string PersonalRelativePathPrefix = string.Format("{0}/{1}", "portals", "personal");

		// Token: 0x04008F4C RID: 36684
		public static string HubRelativePathPrefix = string.Format("{0}/{1}", "portals", "hub");
	}
}
