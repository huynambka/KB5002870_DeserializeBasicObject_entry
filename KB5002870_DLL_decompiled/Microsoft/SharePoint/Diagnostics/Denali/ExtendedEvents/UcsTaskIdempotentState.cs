namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum UcsTaskIdempotentState
{
	NotScheduled = 1,
	Running = 3,
	RunningAndReScheduled = 4,
	Scheduled = 2,
	xNotInit = 0
}
