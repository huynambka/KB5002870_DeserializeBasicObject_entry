namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverBrokerTransmissionAcksmEvent
{
	AckTimerExpired,
	ReceivedNewMessages,
	SentMessages,
	SubmitAckIfNeeded,
	TooManyUnacknowledgedMessages,
	Reset,
	MaxEvent,
	NoEvent
}
