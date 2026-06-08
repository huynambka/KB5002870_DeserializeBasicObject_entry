namespace Microsoft.ProjectServer.Client;

public enum JobState
{
	Unknown,
	ReadyForProcessing,
	SendIncomplete,
	Processing,
	Success,
	Failed,
	FailedNotBlocking,
	ProcessingDeferred,
	CorrelationBlocked,
	Canceled,
	OnHold,
	Sleeping,
	ReadyForLaunch,
	LastState
}
