namespace Microsoft.SharePoint.Diagnostics;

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
