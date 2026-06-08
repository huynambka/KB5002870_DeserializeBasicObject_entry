namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrWsfcChangeNotifierStatus
{
	Starting,
	WaitingForClusterAvailability,
	WaitingForNodeAvailability,
	WaitingForNodeOnline,
	Running,
	WaitingForEvent,
	Stopping,
	Stopped
}
