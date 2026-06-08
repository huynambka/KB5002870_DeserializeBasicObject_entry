namespace Microsoft.SharePoint;

public enum IngestionTaskStatus
{
	None,
	Created,
	Queued,
	InProgress,
	Completed,
	CompletedWithErrors,
	Failed,
	Validated,
	TransientError
}
