using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPSiteSubscription))]
internal class SPSiteSubscriptionWrapper : SPWrapperBase<SPSiteSubscription>, ISPSiteSubscription
{
	public bool HasMultipleTenantInstances => Get<bool>(null, "HasMultipleTenantInstances");

	public SPSiteSubscriptionIdentifier Id => Get<SPSiteSubscriptionIdentifier>(null, "Id");

	public SPSiteSubscriptionWrapper(SPSiteSubscription underlying, ISelma selma)
		: base(underlying, selma)
	{
	}
}
