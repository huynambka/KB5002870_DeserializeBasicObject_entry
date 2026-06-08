using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("B679C814-3031-4e2b-90E3-736EA3D978F7")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServiceInstanceDependencyCollection : SPPersistedDependencyCollection<SPServiceInstance>
{
	public SPServiceInstanceDependencyCollection(SPService service)
		: base((SPPersistedObject)service)
	{
	}
}
