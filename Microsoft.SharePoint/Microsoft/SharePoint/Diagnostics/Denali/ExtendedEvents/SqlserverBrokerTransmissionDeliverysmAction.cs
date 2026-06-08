using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002743 RID: 10051
	internal enum SqlserverBrokerTransmissionDeliverysmAction
	{
		// Token: 0x0400F6C4 RID: 63172
		CancelDeliveryTimer = 1,
		// Token: 0x0400F6C5 RID: 63173
		CheckForDeletedEndpoint = 14,
		// Token: 0x0400F6C6 RID: 63174
		CheckForIdle = 9,
		// Token: 0x0400F6C7 RID: 63175
		DialogEndpointDeleted = 12,
		// Token: 0x0400F6C8 RID: 63176
		EnterResending = 3,
		// Token: 0x0400F6C9 RID: 63177
		IncrementResendCount = 13,
		// Token: 0x0400F6CA RID: 63178
		LeaveResending = 4,
		// Token: 0x0400F6CB RID: 63179
		MaxAction = 15,
		// Token: 0x0400F6CC RID: 63180
		NullAction = 0,
		// Token: 0x0400F6CD RID: 63181
		ProcessSendError = 10,
		// Token: 0x0400F6CE RID: 63182
		ResetSendErrors,
		// Token: 0x0400F6CF RID: 63183
		ResetSendInformation = 8,
		// Token: 0x0400F6D0 RID: 63184
		SendAck = 7,
		// Token: 0x0400F6D1 RID: 63185
		SendMessages = 5,
		// Token: 0x0400F6D2 RID: 63186
		SentMessages,
		// Token: 0x0400F6D3 RID: 63187
		SetDeliveryTimer = 2
	}
}
