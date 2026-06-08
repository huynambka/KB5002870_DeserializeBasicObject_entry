using System;

namespace Microsoft.SharePoint.Publishing;

internal class UsageAnalyticsInfo
{
	internal static string AnalyticsPropertySiteId = "SiteId";

	internal static string AnalyticsPropertyOriginalUrl = "OriginalUrl";

	internal static string AnalyticsPropertyWebId = "WebId";

	internal static string AnalyticsPropertyUsageAnalyticsId = "UsageAnalyticsId";

	internal Guid SiteId { get; set; }

	internal string OriginalUrl { get; set; }

	internal Guid WebId { get; set; }

	internal string UsageAnalyticsId { get; set; }
}
