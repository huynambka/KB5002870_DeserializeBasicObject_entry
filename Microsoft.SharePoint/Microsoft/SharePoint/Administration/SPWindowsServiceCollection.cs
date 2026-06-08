using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A81 RID: 2689
	[Guid("9D73F8B1-3198-4f86-BCC9-22C1DE8D05B7")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWindowsServiceCollection : SPPersistedChildCollection<SPWindowsService>
	{
		// Token: 0x060072DE RID: 29406 RVA: 0x0034DF01 File Offset: 0x0034C101
		internal SPWindowsServiceCollection(SPFarm farm)
			: base(farm)
		{
		}
	}
}
