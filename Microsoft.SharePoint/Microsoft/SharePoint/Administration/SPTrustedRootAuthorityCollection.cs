using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A3B RID: 2619
	[Guid("3112EDBE-4CAD-440A-B5DE-952E63FEDD6B")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPTrustedRootAuthorityCollection : SPPersistedChildCollection<SPTrustedRootAuthority>
	{
		// Token: 0x06006D3E RID: 27966 RVA: 0x00333E88 File Offset: 0x00332088
		internal SPTrustedRootAuthorityCollection(SPTrustedRootAuthorityManager parent)
			: base(parent)
		{
		}
	}
}
