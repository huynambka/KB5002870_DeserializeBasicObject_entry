using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002A90 RID: 10896
	internal enum SqlserverBrokerTransmissionDeliverysmAction
	{
		// Token: 0x04011263 RID: 70243
		NullAction,
		// Token: 0x04011264 RID: 70244
		CancelDeliveryTimer,
		// Token: 0x04011265 RID: 70245
		SetDeliveryTimer,
		// Token: 0x04011266 RID: 70246
		EnterResending,
		// Token: 0x04011267 RID: 70247
		LeaveResending,
		// Token: 0x04011268 RID: 70248
		SendMessages,
		// Token: 0x04011269 RID: 70249
		SentMessages,
		// Token: 0x0401126A RID: 70250
		SendAck,
		// Token: 0x0401126B RID: 70251
		ResetSendInformation,
		// Token: 0x0401126C RID: 70252
		CheckForIdle,
		// Token: 0x0401126D RID: 70253
		ProcessSendError,
		// Token: 0x0401126E RID: 70254
		ResetSendErrors,
		// Token: 0x0401126F RID: 70255
		DialogEndpointDeleted,
		// Token: 0x04011270 RID: 70256
		IncrementResendCount,
		// Token: 0x04011271 RID: 70257
		CheckForDeletedEndpoint,
		// Token: 0x04011272 RID: 70258
		MaxAction
	}
}
