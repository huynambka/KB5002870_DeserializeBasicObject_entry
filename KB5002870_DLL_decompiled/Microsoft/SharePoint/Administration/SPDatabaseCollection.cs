using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("B8AAC2DE-4DD1-49fa-8D6C-B369ED1B906E")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDatabaseCollection : SPPersistedChildCollection<SPDatabase>
{
	public SPDatabaseCollection(SPDatabaseServiceInstance service)
		: base((SPPersistedObject)service)
	{
	}
}
