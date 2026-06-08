using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("7E394E82-FBED-4529-BC8E-A17E54EFCAB7")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDatabaseServiceInstanceCollection : SPPersistedChildCollection<SPDatabaseServiceInstance>
{
	public SPDatabaseServiceInstanceCollection(SPServer server)
		: base((SPPersistedObject)server)
	{
	}
}
