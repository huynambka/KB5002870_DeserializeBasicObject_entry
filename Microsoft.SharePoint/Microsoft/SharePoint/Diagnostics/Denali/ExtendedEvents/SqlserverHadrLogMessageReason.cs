using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027A6 RID: 10150
	internal enum SqlserverHadrLogMessageReason
	{
		// Token: 0x0400FA0B RID: 64011
		AckForUnsentMessage = 26,
		// Token: 0x0400FA0C RID: 64012
		ArriveAtCaptureApplyLayer = 5,
		// Token: 0x0400FA0D RID: 64013
		FailedPartnerCreate = 16,
		// Token: 0x0400FA0E RID: 64014
		InvalidConfigDbr = 19,
		// Token: 0x0400FA0F RID: 64015
		InvalidConfigStateChange = 10,
		// Token: 0x0400FA10 RID: 64016
		InvalidDbr = 14,
		// Token: 0x0400FA11 RID: 64017
		InvalidMessageFormat = 23,
		// Token: 0x0400FA12 RID: 64018
		InvalidMessageFormatPartner = 34,
		// Token: 0x0400FA13 RID: 64019
		InvalidMessageType = 9,
		// Token: 0x0400FA14 RID: 64020
		InvalidReplicaObject = 8,
		// Token: 0x0400FA15 RID: 64021
		InvalidSynSeqNo = 20,
		// Token: 0x0400FA16 RID: 64022
		InvalidTransportObject = 7,
		// Token: 0x0400FA17 RID: 64023
		InvalidTransportPartnerCreate = 15,
		// Token: 0x0400FA18 RID: 64024
		InvalidUnmarshallCall = 27,
		// Token: 0x0400FA19 RID: 64025
		MemoryAllocationFailure = 21,
		// Token: 0x0400FA1A RID: 64026
		MessageLogReasonCount = 36,
		// Token: 0x0400FA1B RID: 64027
		MismatchedSessionId = 11,
		// Token: 0x0400FA1C RID: 64028
		NoReasonSpecified = 0,
		// Token: 0x0400FA1D RID: 64029
		NoSessionAvailable = 17,
		// Token: 0x0400FA1E RID: 64030
		NullSessionGuid,
		// Token: 0x0400FA1F RID: 64031
		PingReceived = 6,
		// Token: 0x0400FA20 RID: 64032
		QueuedToPartner = 4,
		// Token: 0x0400FA21 RID: 64033
		ReplicaCannotReceiveMessages = 25,
		// Token: 0x0400FA22 RID: 64034
		ReplicaDestructing = 24,
		// Token: 0x0400FA23 RID: 64035
		ResendDueToUCSSendFailure = 1,
		// Token: 0x0400FA24 RID: 64036
		RoutableMessage = 3,
		// Token: 0x0400FA25 RID: 64037
		ScanVersionMismatch = 29,
		// Token: 0x0400FA26 RID: 64038
		SeqNoOutOfOrder = 12,
		// Token: 0x0400FA27 RID: 64039
		SuccessfullyUnmarshalled = 2,
		// Token: 0x0400FA28 RID: 64040
		TaskSchedulingFailure = 22,
		// Token: 0x0400FA29 RID: 64041
		TraceFlagRandomDrop = 13,
		// Token: 0x0400FA2A RID: 64042
		UcsSendFailure = 30,
		// Token: 0x0400FA2B RID: 64043
		UnableToAllocate = 28,
		// Token: 0x0400FA2C RID: 64044
		UnableToRouteFsMsg = 32,
		// Token: 0x0400FA2D RID: 64045
		UnableToRouteLogMsg = 31,
		// Token: 0x0400FA2E RID: 64046
		UnsupportedMessageVersion = 35,
		// Token: 0x0400FA2F RID: 64047
		UnsupportedPartnerMsgType = 33
	}
}
