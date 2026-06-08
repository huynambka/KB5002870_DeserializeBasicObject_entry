using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030AA RID: 12458
	[Guid("FF3E22F8-1523-4943-8759-60F35178BDAE")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUpgradeSessionCollection : SPPersistedChildCollection<SPUpgradeSession>
	{
		// Token: 0x0601E313 RID: 123667 RVA: 0x00A73388 File Offset: 0x00A71588
		internal SPUpgradeSessionCollection(SPFarm farm)
			: base(farm)
		{
		}
	}
}
