using System;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B3C RID: 6972
	[Flags]
	public enum SPClaimProviderOperationOptions
	{
		// Token: 0x0400B73E RID: 46910
		None = 0,
		// Token: 0x0400B73F RID: 46911
		OverrideContextRules = 1,
		// Token: 0x0400B740 RID: 46912
		OverrideDefaultFlag = 2,
		// Token: 0x0400B741 RID: 46913
		AllZones = 4,
		// Token: 0x0400B742 RID: 46914
		WindowsRequired = 8,
		// Token: 0x0400B743 RID: 46915
		OverrideVisibleConfiguration = 16,
		// Token: 0x0400B744 RID: 46916
		DisableHierarchyAugmentation = 32
	}
}
