namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrSessionState
{
	Configuring = 1,
	Connected = 5,
	Count = 7,
	Destructing = 6,
	Failure = 4,
	FailurePendingSend = 3,
	Timeout = 2,
	Uninitialized = 0
}
