using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class PartitionMoveWorkItemQueue
{
	private static class Strings
	{
		public static readonly string WorkItemCancelling = "Cancelling current work item.";
	}

	public static readonly string HeartbeatIntervalPropertyName = "PartitionMoveHeartbeatInMinutes";

	public static readonly int DefaultHeartbeatIntervalInMinutes = 2880;

	private static Dictionary<Guid, PartitionMoveWorkItemQueue> Queues = new Dictionary<Guid, PartitionMoveWorkItemQueue>();

	private SearchServiceApplication ssa;

	private PartitionMoveStateAccessor stateAccessor;

	private Dictionary<PartitionMove, PartitionMoveWorkItem> workItems;

	private TimeSpan workItemHeartbeatInterval;

	private object queueLock;

	public static PartitionMoveWorkItemQueue GetQueue(SearchServiceApplication ssa)
	{
		if (!Queues.ContainsKey(((SPPersistedObject)ssa).Id))
		{
			int minutes = DefaultHeartbeatIntervalInMinutes;
			try
			{
				minutes = RebalancerUtil.GetPropertyWriteDefaultIfNotFound(ssa, HeartbeatIntervalPropertyName, DefaultHeartbeatIntervalInMinutes);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16868947u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "CrawlLog.RemoveDocumentsFromSearchResults: Unable to read SSA property {0}. Using default. {1}", HeartbeatIntervalPropertyName, ex.ToString());
			}
			PartitionMoveWorkItemQueue partitionMoveWorkItemQueue = null;
			try
			{
				TimeSpan timeSpan = new TimeSpan(0, minutes, 0);
				partitionMoveWorkItemQueue = new PartitionMoveWorkItemQueue(ssa, timeSpan);
				partitionMoveWorkItemQueue.Initialize();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(921693u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionMoveWorkItemQueue.GetQueue: Failed to initialize queue due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex2.Message, ex2.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex2));
				return null;
			}
			Queues.Add(((SPPersistedObject)ssa).Id, partitionMoveWorkItemQueue);
		}
		return Queues[((SPPersistedObject)ssa).Id];
	}

	private PartitionMoveWorkItemQueue(SearchServiceApplication ssa, TimeSpan workItemHeartbeatInterval)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentException("SearchServiceApplication is null.");
		}
		this.ssa = ssa;
		stateAccessor = new PartitionMoveStateAccessor(this.ssa);
		workItems = new Dictionary<PartitionMove, PartitionMoveWorkItem>();
		this.workItemHeartbeatInterval = workItemHeartbeatInterval;
		queueLock = new object();
	}

	public PartitionMoveWorkItem GetNextWorkItem()
	{
		PartitionChangeController partitionChangeController = new PartitionChangeController(ssa);
		PartitionMoveJobState partitionMoveJobState = PartitionMoveJobState.WaitingForJob;
		try
		{
			PartitionChangeType changeType = partitionChangeController.GetChangeType();
			if (changeType != PartitionChangeType.Move)
			{
				throw new InvalidOperationException("Expected change type of Move!");
			}
			partitionMoveJobState = (PartitionMoveJobState)partitionChangeController.GetChangeState(PartitionChangeType.Move);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(921696u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionMoveWorkItem.GetNextWorkItem: Update failed.  Failed to get change state state due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex.Message, ex.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex));
			return null;
		}
		switch (partitionMoveJobState)
		{
		case PartitionMoveJobState.WaitingForJob:
			return null;
		default:
			ULS.SendTraceTag(921697u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionMoveWorkItem.GetNextWorkItem: Invalid job state: {0}", partitionMoveJobState.ToString());
			return null;
		case PartitionMoveJobState.Executing:
		case PartitionMoveJobState.Stopping:
		{
			List<PartitionMove> list = new List<PartitionMove>();
			try
			{
				list = stateAccessor.GetPartitionMoveStates();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(921698u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionMoveWorkItemQueue.GetNextWorkItem: Failed to read partition moves due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex2.Message, ex2.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex2));
				return null;
			}
			lock (queueLock)
			{
				bool flag = false;
				while (!flag)
				{
					flag = UpdateOutstandingWorkItems(partitionMoveJobState, list);
				}
				List<PartitionMove> list2 = new List<PartitionMove>();
				foreach (PartitionMove item in list)
				{
					if (!workItems.ContainsKey(item) && (item.Location != PartitionLocation.Destination || item.CurrentWorkItemStatus.State != WorkItemState.Complete || item.CurrentWorkItemType != WorkItemType.DeleteFromSource) && (partitionMoveJobState != PartitionMoveJobState.Stopping || item.Location != PartitionLocation.Source || item.CurrentWorkItemStatus.State != WorkItemState.Complete || item.CurrentWorkItemType != WorkItemType.None))
					{
						list2.Add(item);
					}
				}
				List<Guid> list3 = new List<Guid>();
				foreach (PartitionMove key in workItems.Keys)
				{
					if (key.CurrentWorkItemType == WorkItemType.DeleteFromSource)
					{
						list3.Add(key.SourceDatabaseID);
					}
					else if (key.CurrentWorkItemType == WorkItemType.CopyToDestination)
					{
						list3.Add(key.DestinationDatabaseID);
					}
				}
				PartitionMoveWorkItem partitionMoveWorkItem = null;
				PartitionMove partitionMove = null;
				foreach (PartitionMove item2 in list2)
				{
					switch (item2.Location)
					{
					case PartitionLocation.Source:
						if (!list3.Contains(item2.DestinationDatabaseID))
						{
							partitionMoveWorkItem = new PartitionMoveWorkItem(WorkItemType.CopyToDestination, item2);
						}
						break;
					case PartitionLocation.Both:
						if (!list3.Contains(item2.SourceDatabaseID))
						{
							partitionMoveWorkItem = new PartitionMoveWorkItem(WorkItemType.DeleteFromSource, item2);
						}
						break;
					default:
						ULS.SendTraceTag(921728u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Unexpected partition state.  Partition ID {0} Location: {1} Current job state: {2}", item2.PartitionID, item2.Location.ToString(), partitionMoveJobState);
						break;
					}
					if (partitionMoveWorkItem != null)
					{
						partitionMove = item2;
						break;
					}
				}
				if (partitionMoveWorkItem == null)
				{
					return null;
				}
				partitionMove.CurrentWorkItemType = partitionMoveWorkItem.Type;
				partitionMove.CurrentWorkItemStatus.State = WorkItemState.Executing;
				try
				{
					stateAccessor.SetPartitionMoveState(partitionMove);
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(921731u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionMoveWorkItem.GetNextWorkItem: Not returning a work item because we failed to persist move state due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex3.Message, ex3.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex3));
					return null;
				}
				workItems.Add(partitionMove, partitionMoveWorkItem);
				return partitionMoveWorkItem;
			}
		}
		}
	}

	private void Initialize()
	{
		PartitionChangeController partitionChangeController = new PartitionChangeController(ssa);
		PartitionMoveJobState partitionMoveJobState = PartitionMoveJobState.WaitingForJob;
		PartitionChangeType changeType = partitionChangeController.GetChangeType();
		if (changeType != PartitionChangeType.Move)
		{
			throw new InvalidOperationException("Expected change type of Move!");
		}
		if (partitionChangeController.GetChangeState(PartitionChangeType.Move) == 0)
		{
			return;
		}
		List<PartitionMove> partitionMoveStates = stateAccessor.GetPartitionMoveStates();
		foreach (PartitionMove item in partitionMoveStates)
		{
			if (item.CurrentWorkItemStatus.State == WorkItemState.Executing)
			{
				item.CurrentWorkItemStatus.State = WorkItemState.Failed;
			}
		}
		stateAccessor.SetPartitionMoveStates(partitionMoveStates);
	}

	private bool UpdateOutstandingWorkItems(PartitionMoveJobState currentJobState, List<PartitionMove> moves)
	{
		foreach (PartitionMoveWorkItem value in workItems.Values)
		{
			value.CancelIfExceedsHeartbeat(workItemHeartbeatInterval);
		}
		List<PartitionMove> list = new List<PartitionMove>();
		foreach (PartitionMove move in moves)
		{
			if (!workItems.ContainsKey(move))
			{
				continue;
			}
			WorkItemStatus currentWorkItemStatus = move.CurrentWorkItemStatus;
			PartitionLocation location = move.Location;
			PartitionMoveWorkItem partitionMoveWorkItem = workItems[move];
			WorkItemStatus status = partitionMoveWorkItem.GetStatus();
			move.CurrentWorkItemStatus.State = status.State;
			move.CurrentWorkItemStatus.PercentProgress = status.PercentProgress;
			move.CurrentWorkItemStatus.TimeToCompletion = status.TimeToCompletion;
			move.CurrentWorkItemStatus.LastUpdateTime = status.LastUpdateTime;
			move.CurrentWorkItemStatus.AttemptNumber = status.AttemptNumber;
			move.CurrentWorkItemStatus.Message = status.Message;
			if (move.CurrentWorkItemStatus.State == WorkItemState.Complete)
			{
				switch (partitionMoveWorkItem.Type)
				{
				case WorkItemType.CopyToDestination:
					move.Location = PartitionLocation.Both;
					break;
				case WorkItemType.DeleteFromSource:
					move.Location = PartitionLocation.Destination;
					break;
				}
				list.Add(move);
			}
			else if (move.CurrentWorkItemStatus.State == WorkItemState.Failed)
			{
				list.Add(move);
			}
			else if (move.CurrentWorkItemStatus.State == WorkItemState.Cancelling)
			{
				move.CurrentWorkItemStatus.Message = Strings.WorkItemCancelling;
			}
			try
			{
				stateAccessor.SetPartitionMoveState(move);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(921733u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionMoveWorkItemQueue.UpdateOutstandingWorkItems: Failed to write partition move due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex.Message, ex.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex));
				move.Location = location;
				move.CurrentWorkItemStatus.State = currentWorkItemStatus.State;
				move.CurrentWorkItemStatus.PercentProgress = currentWorkItemStatus.PercentProgress;
				move.CurrentWorkItemStatus.TimeToCompletion = currentWorkItemStatus.TimeToCompletion;
				move.CurrentWorkItemStatus.LastUpdateTime = currentWorkItemStatus.LastUpdateTime;
				move.CurrentWorkItemStatus.AttemptNumber = currentWorkItemStatus.AttemptNumber;
				move.CurrentWorkItemStatus.Message = currentWorkItemStatus.Message;
				return false;
			}
		}
		foreach (PartitionMove item in list)
		{
			workItems.Remove(item);
		}
		return true;
	}
}
