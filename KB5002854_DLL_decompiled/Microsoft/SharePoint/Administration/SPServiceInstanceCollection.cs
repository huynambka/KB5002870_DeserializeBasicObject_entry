using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("B089C872-3220-43C5-A503-833986C09275")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServiceInstanceCollection : SPPersistedChildCollection<SPServiceInstance>
{
	public SPServiceInstanceCollection(SPServer server)
		: base((SPPersistedObject)server)
	{
	}
}
