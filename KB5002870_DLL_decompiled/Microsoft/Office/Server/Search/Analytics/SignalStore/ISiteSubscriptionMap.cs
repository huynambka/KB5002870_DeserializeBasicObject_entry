using System;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal interface ISiteSubscriptionMap
{
	bool TryGetSiteSubscription(Guid orgId, out Guid siteSubscriptionId);
}
