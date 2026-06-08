using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E82 RID: 7810
	[ClientCallableType]
	public enum SharingLinkKind
	{
		// Token: 0x0400C973 RID: 51571
		Uninitialized,
		// Token: 0x0400C974 RID: 51572
		Direct,
		// Token: 0x0400C975 RID: 51573
		OrganizationView,
		// Token: 0x0400C976 RID: 51574
		OrganizationEdit,
		// Token: 0x0400C977 RID: 51575
		AnonymousView,
		// Token: 0x0400C978 RID: 51576
		AnonymousEdit,
		// Token: 0x0400C979 RID: 51577
		Flexible
	}
}
