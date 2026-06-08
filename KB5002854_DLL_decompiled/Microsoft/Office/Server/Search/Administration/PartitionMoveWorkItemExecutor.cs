using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class PartitionMoveWorkItemExecutor
{
	private static class Strings
	{
		public static readonly string InitializingWorkItem = "Initializing work item";

		public static readonly string FormatWorkingOnTable_TableName = "Working on table {0}.";

		public static readonly string WorkingOnAdminData = "Updating administrative data.";

		public static readonly string FormatTableDone_TableName = "Table {0} complete.";

		public static readonly string AdminDataDone = "Administrative data update complete.";

		public static readonly string FormatMoveFailed_Msg = "Partition move failed in executor.  {0}";

		public static readonly string MoveComplete = "Partition move completed.";

		public static readonly string MoveCancelling = "Cancelling.";

		public static readonly string FormatFailedFromException_Msg_StackTrace_AddlInfo = "Executor failed.  Threw exception.  Message: {0} Stack trace: {1} Additional Info: {2}";
	}

	private SearchServiceApplication ssa;

	private PartitionMoveWorkItem workItem;

	public PartitionMoveWorkItemExecutor(SearchServiceApplication ssa, PartitionMoveWorkItem workItem)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		this.ssa = ssa;
		if (workItem == null)
		{
			throw new ArgumentNullException("workItem");
		}
		this.workItem = workItem;
	}

	private bool ExecuteCanThrow()
	{
		if (!ssa.IsAdminDBOnline)
		{
			ULS.SendTraceTag(921678u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionMoveWorkItemExecutor.Execute:  Admin database is not online.");
			return false;
		}
		int num = ssa.IsPaused();
		int num2 = 32;
		if (num2 != (num & num2))
		{
			ULS.SendTraceTag(921679u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionMoveWorkItemExecutor.Execute:  Search service application is not paused for refactoring.");
			return false;
		}
		SearchAdminDatabase searchAdminDatabase = ssa.SearchAdminDatabase;
		CrawlStore crawlStore;
		try
		{
			crawlStore = ssa.CrawlStores[workItem.SourceID];
		}
		catch (KeyNotFoundException ex)
		{
			ULS.SendTraceTag(921680u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionMoveWorkItemExecutor.Execute:  Caught KeyNotFoundException - Source crawl store ID not found: {0}  Message: {1}  Stack trace: {2}", workItem.SourceID, ex.Message, ex.StackTrace);
			return false;
		}
		CrawlStore crawlStore2;
		try
		{
			crawlStore2 = ssa.CrawlStores[workItem.DestinationID];
		}
		catch (KeyNotFoundException ex2)
		{
			ULS.SendTraceTag(921681u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionMoveWorkItemExecutor.Execute:  Caught KeyNotFoundException - Destination crawl store ID not found: {0}  Message: {1}  Stack trace: {2}", workItem.DestinationID, ex2.Message, ex2.StackTrace);
			return false;
		}
		IList<DataMoveInfo> list = new List<DataMoveInfo>();
		RebalancerConfiguration rebalancerConfiguration = RebalancerConfiguration.ReadFromRegistry(ssa);
		int estimatedDocumentMovesPerSecond = rebalancerConfiguration.EstimatedDocumentMovesPerSecond;
		int rebalancingMoveOnlyNotDeleted = rebalancerConfiguration.RebalancingMoveOnlyNotDeleted;
		list.Add(DataMoveInfo.PartitionedTable("MSSCrawlURL", "PartitionID", "DocID", 25, workItem.DocumentCount, estimatedDocumentMovesPerSecond));
		list.Add(DataMoveInfo.PartitionedTable("MSSCrawlURLReport", "PartitionID", "URLID", 25, workItem.DocumentCount, estimatedDocumentMovesPerSecond));
		list.Add(DataMoveInfo.PartitionedTable("MSSCrawlURLLog", "PartitionID", "DocID", 5, workItem.DocumentCount, estimatedDocumentMovesPerSecond));
		DataMoveInfo dataMoveInfo = DataMoveInfo.PartitionedTable("MSSCrawlQueue", "PartitionID", "DocID", 15, workItem.DocumentCount, estimatedDocumentMovesPerSecond);
		dataMoveInfo.ExcludeColumn("SeqID");
		dataMoveInfo.ExcludeColumn("LastCrawlID");
		list.Add(dataMoveInfo);
		DataMoveInfo dataMoveInfo2 = DataMoveInfo.PartitionedTable("MSSCrawlLinks", "PartitionID", "DocID", 15, workItem.DocumentCount, estimatedDocumentMovesPerSecond);
		dataMoveInfo2.ExcludeColumn("LinkID");
		list.Add(dataMoveInfo2);
		list.Add(DataMoveInfo.PartitionedTable("MSSChangeLogCookies", "PartitionID", "DocID", 1, workItem.DocumentCount, estimatedDocumentMovesPerSecond));
		list.Add(DataMoveInfo.PartitionedTable("MSSCrawlPostponedQueue", "PartitionID", "DocID", 3, workItem.DocumentCount, estimatedDocumentMovesPerSecond));
		list.Add(DataMoveInfo.AdminUpdate());
		WorkItemStatus workItemStatus = new WorkItemStatus(WorkItemState.Executing, 0, new TimeSpan(0L), DateTime.UtcNow);
		workItemStatus.AttemptNumber = ++workItem.GetStatus().AttemptNumber;
		workItemStatus.Message = Strings.InitializingWorkItem;
		foreach (DataMoveInfo item in list)
		{
			workItemStatus.TimeToCompletion += item.EstimatedDuration;
		}
		ULS.SendTraceTag(921682u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Excuting work item '{0}' for partition ID {1} source {2} dest {3}", workItem.Type.ToString(), workItem.PartitionID, workItem.SourceID, workItem.DestinationID);
		PartitionMover partitionMover = new PartitionMover(searchAdminDatabase);
		bool flag = false;
		string text = string.Empty;
		foreach (DataMoveInfo item2 in list)
		{
			if (item2.Type == DataMoveType.PartitionedTable)
			{
				workItemStatus.Message = string.Format(Strings.FormatWorkingOnTable_TableName, item2.TableName);
			}
			else if (item2.Type == DataMoveType.AdminUpdate)
			{
				workItemStatus.Message = string.Format(Strings.WorkingOnAdminData);
			}
			if (!workItem.UpdateStatus(workItemStatus))
			{
				ULS.SendTraceTag(921683u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Work item cancelled by external request: '{0}' for partition ID {1} source {2} dest {3}", workItem.Type.ToString(), workItem.PartitionID, workItem.SourceID, workItem.DestinationID);
				return false;
			}
			try
			{
				switch (workItem.Type)
				{
				case WorkItemType.CopyToDestination:
					if (item2.Type == DataMoveType.PartitionedTable)
					{
						partitionMover.CopyPartition(crawlStore, crawlStore2, workItem.PartitionID, item2, rebalancingMoveOnlyNotDeleted);
					}
					break;
				case WorkItemType.DeleteFromSource:
					if (item2.Type == DataMoveType.PartitionedTable)
					{
						partitionMover.DeletePartition(crawlStore, workItem.PartitionID, item2, rebalancingMoveOnlyNotDeleted);
					}
					else if (item2.Type == DataMoveType.AdminUpdate)
					{
						partitionMover.SetPartitionOwner(crawlStore2, workItem.PartitionID);
						partitionMover.SetInProgressCrawlDataForPartition(crawlStore2, workItem.PartitionID);
						partitionMover.RecalculateInProgressCrawlsForCrawlStore(crawlStore);
					}
					break;
				default:
					throw new InvalidOperationException("Invalid work item type.");
				}
			}
			catch (Exception ex3)
			{
				text = $"PartitionMoveWorkItemExecutor.Execute caught exception.  Message: {ex3.Message}  StackTrace: {ex3.StackTrace}  Additional Information: {SqlExceptionReader.GetSqlErrorsAsString(ex3)}";
				ULS.SendTraceTag(921684u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, text);
				flag = true;
			}
			if (!flag)
			{
				workItemStatus.PercentProgress += item2.PercentOfPartition;
				workItemStatus.TimeToCompletion -= item2.EstimatedDuration;
				if (item2.Type == DataMoveType.PartitionedTable)
				{
					workItemStatus.Message = string.Format(Strings.FormatTableDone_TableName, item2.TableName);
				}
				else if (item2.Type == DataMoveType.AdminUpdate)
				{
					workItemStatus.Message = Strings.AdminDataDone;
				}
				if (!workItem.UpdateStatus(workItemStatus))
				{
					ULS.SendTraceTag(921685u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Work item cancelled by external request: '{0}' for partition ID {1} source {2} dest {3}", workItem.Type.ToString(), workItem.PartitionID, workItem.SourceID, workItem.DestinationID);
					return false;
				}
				continue;
			}
			break;
		}
		if (flag)
		{
			workItemStatus.State = WorkItemState.Failed;
			workItemStatus.LastUpdateTime = DateTime.UtcNow;
			workItemStatus.Message = string.Format(Strings.FormatMoveFailed_Msg, text);
		}
		else
		{
			workItemStatus.State = WorkItemState.Complete;
			workItemStatus.PercentProgress = 100;
			workItemStatus.TimeToCompletion = new TimeSpan(0L);
			workItemStatus.LastUpdateTime = DateTime.UtcNow;
			workItemStatus.Message = Strings.MoveComplete;
		}
		if (!workItem.UpdateStatus(workItemStatus))
		{
			ULS.SendTraceTag(921686u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Work item cancelled by external request: '{0}' for partition ID {1} source {2} dest {3}", workItem.Type.ToString(), workItem.PartitionID, workItem.SourceID, workItem.DestinationID);
			return false;
		}
		ULS.SendTraceTag(921687u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Work item completed:  '{0}' for partition ID {1} source {2} dest {3}", workItem.Type.ToString(), workItem.PartitionID, workItem.SourceID, workItem.DestinationID);
		return true;
	}

	public bool Execute()
	{
		try
		{
			return ExecuteCanThrow();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(921688u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionMoveWorkItemExecutor.Execute: ExecuteCanThrow threw exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex.Message, ex.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex));
			try
			{
				WorkItemStatus workItemStatus = new WorkItemStatus(WorkItemState.Executing, 0, new TimeSpan(0L), DateTime.UtcNow);
				workItemStatus.State = WorkItemState.Failed;
				workItemStatus.Message = string.Format(Strings.FormatFailedFromException_Msg_StackTrace_AddlInfo, ex.Message, ex.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex));
				workItem.UpdateStatus(workItemStatus);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(921689u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionMoveWorkItemExecutor.Execute: Failed to update state after ExecuteCanThrow threw an exception due to another exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex2.Message, ex2.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex2));
			}
			return false;
		}
	}
}
