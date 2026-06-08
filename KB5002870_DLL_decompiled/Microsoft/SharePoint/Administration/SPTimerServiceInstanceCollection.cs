using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTimerServiceInstanceCollection : SPPersistedChildCollection<SPTimerServiceInstance>
{
	public SPTimerServiceInstanceCollection(SPServer server)
		: base((SPPersistedObject)server)
	{
	}
}
