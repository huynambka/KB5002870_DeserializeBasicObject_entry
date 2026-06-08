namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrConfigurationState
{
	ConfigRequest = 1,
	Configured = 6,
	Failure = 7,
	LastInitState = 3,
	LastRecvState = 5,
	ReceivedSyn = 4,
	Unconfigured = 0,
	WaitingSynAck = 2,
	eStateCount = 8
}
