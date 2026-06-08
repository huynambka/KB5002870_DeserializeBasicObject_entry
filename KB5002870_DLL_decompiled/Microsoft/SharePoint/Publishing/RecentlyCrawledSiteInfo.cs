using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing;

internal class RecentlyCrawledSiteInfo
{
	internal Guid SiteSubscriptionId = Guid.Empty;

	internal Guid SiteId { get; set; }

	internal string SiteUrl { get; set; }

	internal int ContentSourceId { get; set; }

	internal Guid ContentDatabaseId { get; set; }

	internal Dictionary<string, DateTime> RecentlyCrawledUrls { get; set; }
}
