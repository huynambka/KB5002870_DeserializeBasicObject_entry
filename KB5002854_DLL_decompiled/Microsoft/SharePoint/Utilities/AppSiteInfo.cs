using System;

namespace Microsoft.SharePoint.Utilities;

internal class AppSiteInfo
{
	internal Guid SiteId { get; private set; }

	internal string SubscriptionName { get; private set; }

	internal string AppSiteDomainId { get; private set; }

	internal AppSiteInfo(Guid siteId, string subscriptionName, string appSiteDomainId)
	{
		SiteId = siteId;
		SubscriptionName = subscriptionName;
		AppSiteDomainId = appSiteDomainId;
	}
}
