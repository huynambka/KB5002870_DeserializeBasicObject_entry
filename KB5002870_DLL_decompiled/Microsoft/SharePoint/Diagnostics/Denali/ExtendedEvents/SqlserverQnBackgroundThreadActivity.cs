namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverQnBackgroundThreadActivity
{
	ClockRunStarted = 1,
	ClockRunFinished,
	MasterCleanupTaskStarted,
	MasterCleanupTaskFinished,
	MasterCleanupTaskSkipped
}
