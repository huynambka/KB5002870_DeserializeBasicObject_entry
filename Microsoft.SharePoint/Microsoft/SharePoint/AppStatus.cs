using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001284 RID: 4740
	[ClientCallableType]
	internal enum AppStatus
	{
		// Token: 0x04006EB8 RID: 28344
		InvalidStatus,
		// Token: 0x04006EB9 RID: 28345
		Installing,
		// Token: 0x04006EBA RID: 28346
		Canceling,
		// Token: 0x04006EBB RID: 28347
		Uninstalling,
		// Token: 0x04006EBC RID: 28348
		Installed,
		// Token: 0x04006EBD RID: 28349
		Upgrading,
		// Token: 0x04006EBE RID: 28350
		Initialized,
		// Token: 0x04006EBF RID: 28351
		UpgradeCanceling,
		// Token: 0x04006EC0 RID: 28352
		Disabling,
		// Token: 0x04006EC1 RID: 28353
		Disabled,
		// Token: 0x04006EC2 RID: 28354
		SecretRolling,
		// Token: 0x04006EC3 RID: 28355
		Recycling,
		// Token: 0x04006EC4 RID: 28356
		Recycled,
		// Token: 0x04006EC5 RID: 28357
		Restoring,
		// Token: 0x04006EC6 RID: 28358
		RestoreCanceling
	}
}
