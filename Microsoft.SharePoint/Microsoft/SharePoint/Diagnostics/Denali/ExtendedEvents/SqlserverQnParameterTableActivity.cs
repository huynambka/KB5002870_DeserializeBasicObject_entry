using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027E3 RID: 10211
	internal enum SqlserverQnParameterTableActivity
	{
		// Token: 0x0400FE80 RID: 65152
		TableCreated = 1,
		// Token: 0x0400FE81 RID: 65153
		TableDropAttempt,
		// Token: 0x0400FE82 RID: 65154
		TableDropAttemptFailed,
		// Token: 0x0400FE83 RID: 65155
		TableDropped,
		// Token: 0x0400FE84 RID: 65156
		TablePinned,
		// Token: 0x0400FE85 RID: 65157
		TableUnpinned,
		// Token: 0x0400FE86 RID: 65158
		SubscriptionCountIncremented,
		// Token: 0x0400FE87 RID: 65159
		SubscriptionCountDecremented,
		// Token: 0x0400FE88 RID: 65160
		UsageCounterReset,
		// Token: 0x0400FE89 RID: 65161
		SubscriptionCleanupTaskStarted,
		// Token: 0x0400FE8A RID: 65162
		SubscriptionCleanupTaskFinished
	}
}
