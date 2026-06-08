using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

public static class SPPointPublishingHelper
{
	public const string HubSiteUrlPropertyName = "PointPublishingHubSiteUrl";

	public const string PointPublishingPersonalSiteTemplate = "POINTPUBLISHINGPERSONAL#0";

	public const string PointPublishingPersonalBlogsSiteTemplate = "POINTPUBLISHINGPERSONAL#1";

	public const string RelativePathPrefix = "portals";

	public static string PersonalRelativePathPrefix = string.Format("{0}/{1}", "portals", "personal");

	public static string HubRelativePathPrefix = string.Format("{0}/{1}", "portals", "hub");

	public static string GetHubSiteUrlOnSiteSubscription(this SPSiteSubscription siteSubscription)
	{
		string result = string.Empty;
		if (siteSubscription == null)
		{
			LogErrorMessage("Site subscription for the current tenant does not exist.");
			return string.Empty;
		}
		if (SPSiteSubscriptionPropertyHelper.GetSiteSubscriptionProperty(siteSubscription, "PointPublishingHubSiteUrl", out string propertyValue))
		{
			result = propertyValue;
		}
		return result;
	}

	public static void SetHubSiteUrlOnSiteSubscription(this SPSiteSubscription siteSubscription, string pointPublishingHubSiteUrl)
	{
		if (siteSubscription != null && pointPublishingHubSiteUrl != null)
		{
			SPSiteSubscriptionPropertyHelper.SetSiteSubscriptionPropertyOrThrow(siteSubscription, "PointPublishingHubSiteUrl", pointPublishingHubSiteUrl);
		}
	}

	internal static void LogErrorMessage(string message)
	{
		LogMessage(message, error: true);
	}

	internal static void LogMessage(string message, bool error = false)
	{
		ULS.SendTraceTag(6140427u, ULSCat.msoulscat_WSS_General, error ? ULSTraceLevel.Unexpected : ULSTraceLevel.Medium, message);
	}
}
