using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002323 RID: 8995
	[SubsetCallableType]
	public enum PermissionContext
	{
		// Token: 0x0400E23F RID: 57919
		CurrentSite,
		// Token: 0x0400E240 RID: 57920
		CurrentList,
		// Token: 0x0400E241 RID: 57921
		CurrentItem,
		// Token: 0x0400E242 RID: 57922
		RootSite,
		// Token: 0x0400E243 RID: 57923
		CurrentFolder
	}
}
