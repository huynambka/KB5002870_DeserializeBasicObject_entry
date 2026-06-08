using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200039C RID: 924
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IUpgradable
	{
		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06002C85 RID: 11397
		bool CanUpgrade { get; }

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06002C86 RID: 11398
		// (set) Token: 0x06002C87 RID: 11399
		bool NeedsUpgrade { get; set; }

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06002C88 RID: 11400
		SPUpgradeContext UpgradeContext { get; }

		// Token: 0x06002C89 RID: 11401
		void Upgrade();

		// Token: 0x06002C8A RID: 11402
		void Upgrade(bool includeChildren);

		// Token: 0x06002C8B RID: 11403
		void Invalidate();
	}
}
