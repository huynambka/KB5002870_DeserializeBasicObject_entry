using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003054 RID: 12372
	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IMigrator
	{
		// Token: 0x170099F5 RID: 39413
		// (get) Token: 0x0601DEDD RID: 122589
		bool IsApplicable { get; }

		// Token: 0x170099F6 RID: 39414
		// (get) Token: 0x0601DEDE RID: 122590
		bool CanMigrate { get; }

		// Token: 0x0601DEDF RID: 122591
		void Migrate();
	}
}
