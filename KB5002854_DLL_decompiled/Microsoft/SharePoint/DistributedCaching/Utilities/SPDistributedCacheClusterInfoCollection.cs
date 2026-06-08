using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Guid("5BFB42CC-EDE3-4663-8EC5-8CAA560DB67D")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPDistributedCacheClusterInfoCollection : SPPersistedChildCollection<SPDistributedCacheClusterInfo>
{
	public SPDistributedCacheClusterInfoCollection(SPDistributedCacheClusterInfoManager parent)
		: base((SPPersistedObject)parent)
	{
	}
}
