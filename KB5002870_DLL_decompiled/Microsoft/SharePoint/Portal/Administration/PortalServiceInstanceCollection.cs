using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PortalServiceInstanceCollection : SPPersistedChildCollection<PortalServiceInstance>
{
	public PortalServiceInstanceCollection(SPServer server)
		: base((SPPersistedObject)(object)server)
	{
	}
}
