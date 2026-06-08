using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A4A RID: 6730
	[Guid("5BFB42CC-EDE3-4663-8EC5-8CAA560DB67D")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPDistributedCacheClusterInfoCollection : SPPersistedChildCollection<SPDistributedCacheClusterInfo>
	{
		// Token: 0x06010DC3 RID: 69059 RVA: 0x0068463A File Offset: 0x0068283A
		public SPDistributedCacheClusterInfoCollection(SPDistributedCacheClusterInfoManager parent)
			: base(parent)
		{
		}
	}
}
