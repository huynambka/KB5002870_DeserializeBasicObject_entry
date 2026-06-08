namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverBrokerActivationState
{
	Started = 1,
	Ended,
	Aborted,
	Notified,
	TaskOutput,
	FailedToStart
}
