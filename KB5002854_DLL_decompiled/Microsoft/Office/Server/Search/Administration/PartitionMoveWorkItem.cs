using System;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class PartitionMoveWorkItem
{
	public readonly WorkItemType Type;

	public readonly int PartitionID;

	public readonly Guid SourceID;

	public readonly Guid DestinationID;

	public readonly int DocumentCount;

	private WorkItemState state;

	private int percentProgress;

	private TimeSpan timeToCompletion;

	private DateTime lastUpdatedTime;

	private int attemptNumber;

	private string statusMessage;

	private object stateLock;

	public PartitionMoveWorkItem(WorkItemType type, PartitionMove partitionMove)
	{
		Type = type;
		PartitionID = partitionMove.PartitionID;
		SourceID = partitionMove.SourceDatabaseID;
		DestinationID = partitionMove.DestinationDatabaseID;
		state = WorkItemState.Executing;
		DocumentCount = partitionMove.DocumentCount;
		percentProgress = 0;
		timeToCompletion = partitionMove.CurrentWorkItemStatus.TimeToCompletion;
		lastUpdatedTime = DateTime.UtcNow;
		attemptNumber = 0;
		statusMessage = string.Empty;
		stateLock = new object();
	}

	public bool UpdateStatus(WorkItemStatus statusUpdate)
	{
		if (state != WorkItemState.Cancelling)
		{
			lock (stateLock)
			{
				if (state == WorkItemState.Cancelling)
				{
					state = WorkItemState.Failed;
					return false;
				}
				state = statusUpdate.State;
				percentProgress = statusUpdate.PercentProgress;
				timeToCompletion = statusUpdate.TimeToCompletion;
				lastUpdatedTime = DateTime.UtcNow;
				attemptNumber = statusUpdate.AttemptNumber;
				statusMessage = statusUpdate.Message;
				return true;
			}
		}
		state = WorkItemState.Failed;
		return false;
	}

	public WorkItemStatus GetStatus()
	{
		lock (stateLock)
		{
			WorkItemStatus workItemStatus = new WorkItemStatus(state, percentProgress, timeToCompletion, lastUpdatedTime);
			workItemStatus.AttemptNumber = attemptNumber;
			workItemStatus.Message = statusMessage;
			return workItemStatus;
		}
	}

	public void CancelIfExceedsHeartbeat(TimeSpan heartbeatInterval)
	{
		if (state != WorkItemState.Executing)
		{
			return;
		}
		lock (stateLock)
		{
			if (state == WorkItemState.Executing && DateTime.UtcNow - lastUpdatedTime > heartbeatInterval)
			{
				state = WorkItemState.Cancelling;
			}
		}
	}
}
