namespace Microsoft.SharePoint.Publishing;

internal static class SitePagesHelper
{
	public const string SitePagesEnabledPropertyName = "SitePagesEnabled";

	public const string FilePickerExternalImageSearchEnabledPropertyName = "FilePickerExternalImageSearchEnabled";

	public static bool IsSitePagesEnabledOnSiteSubscription(this SPSiteSubscription subscription)
	{
		bool result = true;
		if (subscription != null && SPSiteSubscriptionPropertyHelper.GetSiteSubscriptionProperty(subscription, "SitePagesEnabled", out var propertyValue, true))
		{
			result = propertyValue;
		}
		return result;
	}

	public static void SetSitePagesEnabledOnSiteSubscription(this SPSiteSubscription siteSubscription, bool sitePagesEnabled)
	{
		SPSiteSubscriptionPropertyHelper.SetSiteSubscriptionProperty(siteSubscription, "SitePagesEnabled", sitePagesEnabled);
	}

	public static bool IsFilePickerExternalImageSearchEnabledOnSiteSubscription(this SPSiteSubscription subscription)
	{
		bool result = true;
		if (subscription != null && SPSiteSubscriptionPropertyHelper.GetSiteSubscriptionProperty(subscription, "FilePickerExternalImageSearchEnabled", out var propertyValue, true))
		{
			result = propertyValue;
		}
		return result;
	}

	public static void SetFilePickerExternalImageSearchEnabledOnSiteSubscription(this SPSiteSubscription siteSubscription, bool externalImageSearchEnabled)
	{
		SPSiteSubscriptionPropertyHelper.SetSiteSubscriptionProperty(siteSubscription, "FilePickerExternalImageSearchEnabled", externalImageSearchEnabled);
	}
}
