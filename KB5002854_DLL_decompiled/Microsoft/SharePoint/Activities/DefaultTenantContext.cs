using Microsoft.SharePoint.MicroService;

namespace Microsoft.SharePoint.Activities;

internal class DefaultTenantContext : INotificationTenantContext
{
	public string GetTenantId()
	{
		return MicroServiceUtilities.GetMicroserviceSharePointTenantId("notify");
	}
}
