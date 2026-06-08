namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverBrokerTransmissionAcksmState
{
	Idle,
	AckTimerSet,
	AckPending,
	AckAlways,
	AckAlwaysAckPending,
	MaxState,
	BadState,
	NoStateChange,
	Ignore
}
