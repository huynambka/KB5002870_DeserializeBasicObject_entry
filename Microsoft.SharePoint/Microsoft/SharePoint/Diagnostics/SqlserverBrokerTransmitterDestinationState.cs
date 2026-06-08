using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002A97 RID: 10903
	internal enum SqlserverBrokerTransmitterDestinationState
	{
		// Token: 0x040112A5 RID: 70309
		NoConnectionHasSubscription,
		// Token: 0x040112A6 RID: 70310
		NoConnectionNoSubscriptionUnsubscribe,
		// Token: 0x040112A7 RID: 70311
		NotReadyHasSubscription,
		// Token: 0x040112A8 RID: 70312
		NotReadyNoSubscription,
		// Token: 0x040112A9 RID: 70313
		ReadyHasSubscription,
		// Token: 0x040112AA RID: 70314
		ReadyNoSubscription,
		// Token: 0x040112AB RID: 70315
		SuppressHasSubscription,
		// Token: 0x040112AC RID: 70316
		SuppressNoSubscription,
		// Token: 0x040112AD RID: 70317
		ProcessingWaitingSubscription,
		// Token: 0x040112AE RID: 70318
		SuppressedDuringProcessingHasSubscription,
		// Token: 0x040112AF RID: 70319
		SuppressedDuringProcessingNoSubscription,
		// Token: 0x040112B0 RID: 70320
		NoConnectionWaitHasSubscription,
		// Token: 0x040112B1 RID: 70321
		NoConnectionWaitNoSubscription,
		// Token: 0x040112B2 RID: 70322
		NotReadyWaitHasSubscription,
		// Token: 0x040112B3 RID: 70323
		NotReadyWaitNoSubscription,
		// Token: 0x040112B4 RID: 70324
		ReadyWaitHasSubscription,
		// Token: 0x040112B5 RID: 70325
		ReadyWaitNoSubscription,
		// Token: 0x040112B6 RID: 70326
		MaxValidStates,
		// Token: 0x040112B7 RID: 70327
		Error,
		// Token: 0x040112B8 RID: 70328
		Ignore
	}
}
