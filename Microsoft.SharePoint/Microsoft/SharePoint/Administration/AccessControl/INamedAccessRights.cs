using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x0200063C RID: 1596
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal interface INamedAccessRights
	{
		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x06003F27 RID: 16167
		string Name { get; }

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x06003F28 RID: 16168
		IAccessRights AccessRights { get; }
	}
}
