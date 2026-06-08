using System;

namespace Microsoft.SharePoint.TrackedItem
{
	// Token: 0x02001BE2 RID: 7138
	internal enum TrackedItemStorageProvisionStatus
	{
		// Token: 0x0400B9E6 RID: 47590
		Ready,
		// Token: 0x0400B9E7 RID: 47591
		Provisioning,
		// Token: 0x0400B9E8 RID: 47592
		TemporarilyFailed,
		// Token: 0x0400B9E9 RID: 47593
		PermanentlyFailed,
		// Token: 0x0400B9EA RID: 47594
		Disabled
	}
}
