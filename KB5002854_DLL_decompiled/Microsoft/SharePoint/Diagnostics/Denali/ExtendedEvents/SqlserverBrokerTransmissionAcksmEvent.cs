namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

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
