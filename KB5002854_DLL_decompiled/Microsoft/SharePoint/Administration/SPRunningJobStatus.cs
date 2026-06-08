namespace Microsoft.SharePoint.Administration;

public enum SPRunningJobStatus
{
	Scheduled,
	Initialized,
	Succeeded,
	Failed,
	Retry,
	Aborted,
	Pausing,
	Paused
}
