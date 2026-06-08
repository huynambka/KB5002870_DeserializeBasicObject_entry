using System;

namespace Microsoft.Office.Server.Search.Utilities;

public interface ISiteSubscriptionLookup
{
	Guid GetSiteSubscription(Guid orgId);

	Guid GetOrgId(Guid siteSubscriptionId);
}
