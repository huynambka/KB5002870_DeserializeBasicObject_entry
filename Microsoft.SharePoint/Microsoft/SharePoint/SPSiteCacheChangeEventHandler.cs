using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001670 RID: 5744
	// (Invoke) Token: 0x0600E931 RID: 59697
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal delegate void SPSiteCacheChangeEventHandler(object sender, SPSiteCacheEntryChangeEventArgs e);
}
