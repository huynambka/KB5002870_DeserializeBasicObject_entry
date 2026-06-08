namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverBrokerTransmissionDeliverysmEvent
{
	DeliveryTimerExpired = 5,
	DialogEndpointDeleted = 0,
	EnqueuedMessages = 1,
	MaxEvent = 11,
	NoEnqueuedMessages = 9,
	NoEvent = 12,
	ReceivedFullAck = 4,
	ReceivedProgressiveAck = 3,
	SendAck = 10,
	SendCompletion = 8,
	SendError = 2,
	SendMessages = 6,
	SentMessages = 7
}
