using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B98 RID: 7064
	[Guid("4BADB9EC-142F-4ab8-B794-553A96F9CEE8")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTrustedAccessProviderCollection : SPTrustedProviderCollection<SPTrustedAccessProvider>
	{
		// Token: 0x06011945 RID: 72005 RVA: 0x006D1D3C File Offset: 0x006CFF3C
		internal SPTrustedAccessProviderCollection(SPSecurityTokenServiceManager parent)
			: base(parent)
		{
		}
	}
}
