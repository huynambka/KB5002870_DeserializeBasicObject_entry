namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverBrokerTransmissionDeliverysmState
{
	BadState = 6,
	Idle = 0,
	Ignore = 8,
	MaxState = 5,
	NoStateChange = 7,
	ResendingSending = 4,
	ResendingWaiting = 3,
	Sending = 1,
	SendingAck = 2
}
