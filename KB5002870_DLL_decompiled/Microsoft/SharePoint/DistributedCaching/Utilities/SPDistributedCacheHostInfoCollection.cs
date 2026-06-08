using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Guid("CB1BAF22-D68D-4EE1-89D0-C41C0139365D")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDistributedCacheHostInfoCollection : SPPersistedChildCollection<SPDistributedCacheHostInfo>
{
	public SPDistributedCacheHostInfoCollection(SPDistributedCacheClusterInfo parent)
		: base((SPPersistedObject)parent)
	{
	}
}
