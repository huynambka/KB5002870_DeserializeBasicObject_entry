namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverBrokerTransmissionDeliverysmState
{
	Idle,
	Sending,
	SendingAck,
	ResendingWaiting,
	ResendingSending,
	MaxState,
	BadState,
	NoStateChange,
	Ignore
}
