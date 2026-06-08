namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrThreadPoolTaskState
{
	Aborted = 7,
	Completed = 8,
	Created = 0,
	Executing = 6,
	Initialized = 1,
	OnDispatcherQueue = 4,
	OnRedundantQueue = 5,
	OnResourceQueue = 3,
	OnTimerQueue = 2
}
