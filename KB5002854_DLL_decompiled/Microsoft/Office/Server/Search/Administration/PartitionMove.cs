using System;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class PartitionMove
{
	public readonly Guid SSAID;

	public readonly Guid SourceDatabaseID;

	public readonly Guid DestinationDatabaseID;

	public readonly int PartitionID;

	public readonly int DocumentCount;

	public PartitionLocation Location;

	public WorkItemType CurrentWorkItemType;

	public WorkItemStatus CurrentWorkItemStatus;

	public PartitionMove(Guid SSAID, int partitionID, int documentCount, Guid sourceDatabaseID, Guid destinationDatabaseID)
	{
		this.SSAID = SSAID;
		PartitionID = partitionID;
		DocumentCount = documentCount;
		SourceDatabaseID = sourceDatabaseID;
		DestinationDatabaseID = destinationDatabaseID;
		Location = PartitionLocation.Source;
		CurrentWorkItemType = WorkItemType.None;
		CurrentWorkItemStatus = new WorkItemStatus(WorkItemState.Complete, 0, new TimeSpan(0L), DateTime.UtcNow);
		CurrentWorkItemStatus.AttemptNumber = 0;
		CurrentWorkItemStatus.Message = string.Empty;
	}

	public override bool Equals(object obj)
	{
		if (obj is PartitionMove)
		{
			PartitionMove partitionMove = obj as PartitionMove;
			if (partitionMove.SSAID == SSAID && partitionMove.PartitionID == PartitionID && partitionMove.SourceDatabaseID == SourceDatabaseID && partitionMove.DestinationDatabaseID == DestinationDatabaseID)
			{
				return true;
			}
			return false;
		}
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		string text = SSAID.ToString() + PartitionID + SourceDatabaseID.ToString() + DestinationDatabaseID.ToString();
		return text.GetHashCode();
	}

	public static int DocumentCountDescComparer(PartitionMove x, PartitionMove y)
	{
		return y.DocumentCount - x.DocumentCount;
	}
}
