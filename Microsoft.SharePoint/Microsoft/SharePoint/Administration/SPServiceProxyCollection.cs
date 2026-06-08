using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B6F RID: 2927
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServiceProxyCollection : SPPersistedChildCollection<SPServiceProxy>
	{
		// Token: 0x06007CA9 RID: 31913 RVA: 0x00392D71 File Offset: 0x00390F71
		internal SPServiceProxyCollection(SPFarm farm)
			: base(farm)
		{
		}
	}
}
