namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverBrokerTaskIdempotentState
{
	xNotInit,
	NotScheduled,
	Scheduled,
	Running,
	RunningAndReScheduled
}
