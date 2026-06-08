using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002814 RID: 10260
	internal enum UcsTransmitterDestinationState
	{
		// Token: 0x0401018F RID: 65935
		NoConnectionHasSubscription,
		// Token: 0x04010190 RID: 65936
		NoConnectionNoSubscriptionUnsubscribe,
		// Token: 0x04010191 RID: 65937
		NotReadyHasSubscription,
		// Token: 0x04010192 RID: 65938
		NotReadyNoSubscription,
		// Token: 0x04010193 RID: 65939
		ReadyHasSubscription,
		// Token: 0x04010194 RID: 65940
		ReadyNoSubscription,
		// Token: 0x04010195 RID: 65941
		SuppressHasSubscription,
		// Token: 0x04010196 RID: 65942
		SuppressNoSubscription,
		// Token: 0x04010197 RID: 65943
		ProcessingWaitingSubscription,
		// Token: 0x04010198 RID: 65944
		SuppressedDuringProcessingHasSubscription,
		// Token: 0x04010199 RID: 65945
		SuppressedDuringProcessingNoSubscription,
		// Token: 0x0401019A RID: 65946
		NoConnectionWaitHasSubscription,
		// Token: 0x0401019B RID: 65947
		NoConnectionWaitNoSubscription,
		// Token: 0x0401019C RID: 65948
		NotReadyWaitHasSubscription,
		// Token: 0x0401019D RID: 65949
		NotReadyWaitNoSubscription,
		// Token: 0x0401019E RID: 65950
		ReadyWaitHasSubscription,
		// Token: 0x0401019F RID: 65951
		ReadyWaitNoSubscription,
		// Token: 0x040101A0 RID: 65952
		MaxValidStates,
		// Token: 0x040101A1 RID: 65953
		Error,
		// Token: 0x040101A2 RID: 65954
		Ignore
	}
}
