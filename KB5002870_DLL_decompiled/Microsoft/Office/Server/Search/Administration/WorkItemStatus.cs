using System;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class WorkItemStatus
{
	public WorkItemState State;

	public int PercentProgress;

	public TimeSpan TimeToCompletion;

	public DateTime LastUpdateTime;

	public string Message;

	public int AttemptNumber;

	public WorkItemStatus(WorkItemState state, int percentProgress, TimeSpan timeToCompletion, DateTime lastUpdateTime)
	{
		State = state;
		PercentProgress = percentProgress;
		TimeToCompletion = timeToCompletion;
		LastUpdateTime = lastUpdateTime;
		Message = string.Empty;
		AttemptNumber = 0;
	}
}
