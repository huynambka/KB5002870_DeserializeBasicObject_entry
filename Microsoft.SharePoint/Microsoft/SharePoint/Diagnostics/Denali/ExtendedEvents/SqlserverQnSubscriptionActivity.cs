using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027E4 RID: 10212
	internal enum SqlserverQnSubscriptionActivity
	{
		// Token: 0x0400FE8C RID: 65164
		SubscriptionRegistered = 1,
		// Token: 0x0400FE8D RID: 65165
		SubscriptionRewound,
		// Token: 0x0400FE8E RID: 65166
		NotificationSent,
		// Token: 0x0400FE8F RID: 65167
		NotificationFailedBrokerError,
		// Token: 0x0400FE90 RID: 65168
		NotificationFailedNonBrokerError,
		// Token: 0x0400FE91 RID: 65169
		BrokerErrorIntercepted,
		// Token: 0x0400FE92 RID: 65170
		SubscriptionDeletionAttempt,
		// Token: 0x0400FE93 RID: 65171
		SubscriptionDeletionFailed,
		// Token: 0x0400FE94 RID: 65172
		SubscriptionDeleted
	}
}
