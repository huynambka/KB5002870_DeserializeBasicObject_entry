using Microsoft.SharePoint;

namespace Microsoft.Vroom.Wrappers;

internal interface ISPSiteSubscription
{
	bool HasMultipleTenantInstances { get; }

	SPSiteSubscriptionIdentifier Id { get; }
}
