using System;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x0200063B RID: 1595
	internal interface IAccessRights
	{
		// Token: 0x06003F25 RID: 16165
		bool IsSubsetOf(IAccessRights rights);

		// Token: 0x06003F26 RID: 16166
		IAccessRights Union(IAccessRights rights);
	}
}
