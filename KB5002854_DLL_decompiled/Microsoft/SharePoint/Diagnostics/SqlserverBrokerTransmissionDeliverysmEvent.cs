namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverBrokerTransmissionDeliverysmEvent
{
	DialogEndpointDeleted,
	EnqueuedMessages,
	SendError,
	ReceivedProgressiveAck,
	ReceivedFullAck,
	DeliveryTimerExpired,
	SendMessages,
	SentMessages,
	SendCompletion,
	NoEnqueuedMessages,
	SendAck,
	MaxEvent,
	NoEvent
}
