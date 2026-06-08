using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B70 RID: 2928
	[Guid("8C3D3223-B175-403A-ADFB-5A65F48BDCFE")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServiceApplicationProxyCollection : SPPersistedChildCollection<SPServiceApplicationProxy>
	{
		// Token: 0x06007CAA RID: 31914 RVA: 0x00392D7A File Offset: 0x00390F7A
		internal SPServiceApplicationProxyCollection(SPServiceProxy serviceProxy)
			: base(serviceProxy)
		{
		}
	}
}
