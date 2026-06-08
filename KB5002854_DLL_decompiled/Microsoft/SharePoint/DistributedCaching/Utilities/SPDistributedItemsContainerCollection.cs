using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Guid("744F1232-F410-4BA3-8E07-90A0DB22055A")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPDistributedItemsContainerCollection : SPPersistedChildCollection<SPDistributedItemsContainerInfo>
{
	public SPDistributedItemsContainerCollection(SPDistributedCacheClusterInfo parent)
		: base((SPPersistedObject)parent)
	{
	}
}
