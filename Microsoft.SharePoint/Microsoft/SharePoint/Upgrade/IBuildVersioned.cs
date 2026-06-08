using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003057 RID: 12375
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IBuildVersioned
	{
		// Token: 0x170099FA RID: 39418
		// (get) Token: 0x0601DEE4 RID: 122596
		// (set) Token: 0x0601DEE5 RID: 122597
		Version BuildVersion { get; set; }

		// Token: 0x170099FB RID: 39419
		// (get) Token: 0x0601DEE6 RID: 122598
		Version TargetBuildVersion { get; }

		// Token: 0x170099FC RID: 39420
		// (get) Token: 0x0601DEE7 RID: 122599
		Version MinSupportedBuildVersion { get; }
	}
}
