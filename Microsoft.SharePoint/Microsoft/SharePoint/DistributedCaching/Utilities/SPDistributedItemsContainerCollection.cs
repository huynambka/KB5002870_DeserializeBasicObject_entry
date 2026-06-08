using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A47 RID: 6727
	[Guid("744F1232-F410-4BA3-8E07-90A0DB22055A")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPDistributedItemsContainerCollection : SPPersistedChildCollection<SPDistributedItemsContainerInfo>
	{
		// Token: 0x06010DA2 RID: 69026 RVA: 0x006838B3 File Offset: 0x00681AB3
		public SPDistributedItemsContainerCollection(SPDistributedCacheClusterInfo parent)
			: base(parent)
		{
		}
	}
}
