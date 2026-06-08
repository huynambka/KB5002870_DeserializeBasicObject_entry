using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A4E RID: 6734
	[Guid("CB1BAF22-D68D-4EE1-89D0-C41C0139365D")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPDistributedCacheHostInfoCollection : SPPersistedChildCollection<SPDistributedCacheHostInfo>
	{
		// Token: 0x06010DF0 RID: 69104 RVA: 0x00685195 File Offset: 0x00683395
		public SPDistributedCacheHostInfoCollection(SPDistributedCacheClusterInfo parent)
			: base(parent)
		{
		}
	}
}
