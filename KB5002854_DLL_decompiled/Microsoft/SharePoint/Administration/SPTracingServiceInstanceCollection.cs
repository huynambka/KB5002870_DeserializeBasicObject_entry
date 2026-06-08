using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTracingServiceInstanceCollection : SPPersistedChildCollection<SPTracingServiceInstance>
{
	public SPTracingServiceInstanceCollection(SPServer server)
		: base((SPPersistedObject)server)
	{
	}
}
