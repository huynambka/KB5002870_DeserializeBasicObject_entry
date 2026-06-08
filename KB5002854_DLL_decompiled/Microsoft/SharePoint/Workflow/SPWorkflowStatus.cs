namespace Microsoft.SharePoint.Workflow;

public enum SPWorkflowStatus
{
	NotStarted = 0,
	FailedOnStart = 1,
	InProgress = 2,
	ErrorOccurred = 3,
	StoppedByUser = 4,
	Completed = 5,
	FailedOnStartRetrying = 6,
	ErrorOccurredRetrying = 7,
	ViewQueryOverflow = 8,
	Max = 15
}
