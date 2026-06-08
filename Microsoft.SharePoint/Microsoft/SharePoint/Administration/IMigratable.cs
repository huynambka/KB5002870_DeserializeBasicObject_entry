using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200063A RID: 1594
	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IMigratable
	{
		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x06003F20 RID: 16160
		bool IsPaired { get; }

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x06003F21 RID: 16161
		bool CanMigrate { get; }

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x06003F22 RID: 16162
		SPUpgradeContext UpgradeContext { get; }

		// Token: 0x06003F23 RID: 16163
		void Migrate();

		// Token: 0x06003F24 RID: 16164
		void Migrate(bool includeChildren);
	}
}
