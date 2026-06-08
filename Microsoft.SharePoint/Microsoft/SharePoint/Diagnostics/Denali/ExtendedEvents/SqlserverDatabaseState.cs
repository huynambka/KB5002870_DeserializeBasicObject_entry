using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002761 RID: 10081
	internal enum SqlserverDatabaseState
	{
		// Token: 0x0400F821 RID: 63521
		Emergency = 5,
		// Token: 0x0400F822 RID: 63522
		LastAvailableState = 7,
		// Token: 0x0400F823 RID: 63523
		Offline = 6,
		// Token: 0x0400F824 RID: 63524
		Online = 0,
		// Token: 0x0400F825 RID: 63525
		Recovering = 2,
		// Token: 0x0400F826 RID: 63526
		RecoveryPending,
		// Token: 0x0400F827 RID: 63527
		Restoring = 1,
		// Token: 0x0400F828 RID: 63528
		Suspect = 4
	}
}
