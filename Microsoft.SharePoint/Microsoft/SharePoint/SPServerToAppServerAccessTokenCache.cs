using System;
using System.Security.Permissions;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001647 RID: 5703
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPServerToAppServerAccessTokenCache : SPDistributedCache
	{
		// Token: 0x0600E818 RID: 59416 RVA: 0x005B05B8 File Offset: 0x005AE7B8
		internal SPServerToAppServerAccessTokenCache(string name)
			: base(name, TimeSpan.FromHours(24.0), SPDistributedCacheContainerType.DistributedServerToAppServerAccessTokenCache, false)
		{
		}

		// Token: 0x170046D1 RID: 18129
		// (get) Token: 0x0600E819 RID: 59417 RVA: 0x005B05D1 File Offset: 0x005AE7D1
		internal override Type ClassType
		{
			get
			{
				return base.GetType();
			}
		}

		// Token: 0x040091FD RID: 37373
		private const int DefaultExpirationHours = 24;
	}
}
