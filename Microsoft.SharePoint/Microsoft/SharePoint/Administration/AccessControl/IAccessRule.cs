using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x0200063D RID: 1597
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal interface IAccessRule
	{
		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x06003F29 RID: 16169
		string Name { get; }

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x06003F2A RID: 16170
		string DisplayName { get; }

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x06003F2B RID: 16171
		IAccessRights AllowedRights { get; }
	}
}
