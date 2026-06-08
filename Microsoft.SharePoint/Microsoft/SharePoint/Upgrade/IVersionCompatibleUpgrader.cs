using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003052 RID: 12370
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IVersionCompatibleUpgrader
	{
		// Token: 0x170099F3 RID: 39411
		// (get) Token: 0x0601DEDA RID: 122586
		TriState IsBackwardsCompatible { get; }
	}
}
