namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

public enum QueueProcReturnType
{
	Retry,
	Success,
	RetryGroup,
	SucceedGroup,
	AbortGroup,
	CancelGroup,
	SkipGroup,
	OnHold
}
