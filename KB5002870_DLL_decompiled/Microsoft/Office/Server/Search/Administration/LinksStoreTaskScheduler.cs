using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal class LinksStoreTaskScheduler : RefactoringTaskScheduler
{
	private const int NumberOfSqlRetries = 20;

	private RefactoringTaskState taskState;

	public LinksStoreTaskScheduler(RefactoringTask task)
		: base(task)
	{
		if (task.TaskType != RefactoringTaskType.LinksStoreMove && task.TaskType != RefactoringTaskType.LinksStoreSearchAnalyticsMove)
		{
			throw new ArgumentOutOfRangeException("task");
		}
		taskState = base.Task.State;
	}

	public override void Refresh()
	{
		if (base.Task.State == RefactoringTaskState.Completed)
		{
			return;
		}
		bool flag = false;
		batches = base.Task.GetBatches(base.Task.CurrentDocId);
		while (base.Batches.Count > 0)
		{
			SearchApi.RefactoringTaskBatchInfo refactoringTaskBatchInfo = base.Batches[0];
			if (refactoringTaskBatchInfo.state != SearchApi.RefactoringTaskBatchState.Finished)
			{
				break;
			}
			base.Batches.Remove(refactoringTaskBatchInfo);
			flag = true;
		}
		if (flag)
		{
			ULS.SendTraceTag(1070049u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreTaskScheduler: Complete task {0} to move data from {1} to {2}.", base.Task.TaskType, base.Task.DestinationComponentId, base.Task.SourceComponentId);
			taskState = RefactoringTaskState.Completed;
			base.Task.ReportProgress(1L, 1L, 1, 1, taskState);
		}
		else
		{
			base.Task.ReportProgress(0L, 1L, 0, 1, taskState);
		}
	}

	public override bool ScheduleNextBatchOn(string server)
	{
		if (base.Task.TaskType == RefactoringTaskType.LinksStoreSearchAnalyticsMove)
		{
			if (base.Task.GetBatches(base.Task.CurrentDocId).Count != 0)
			{
				return false;
			}
			LinksStoreMoveTaskExecutor.MoveTaskType moveTaskType = (LinksStoreMoveTaskExecutor.MoveTaskType)base.Task.Parts[0];
			ULS.SendTraceTag(2429590u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreTaskScheduler: Schedule run of {0} type to move data rows {1}-{2} from {3} on {4}.", moveTaskType, base.Task.CurrentDocId, base.Task.EndDocId, base.Task.SourceComponentId, server);
			base.Task.CreateBatch(base.Task.CurrentDocId, base.Task.EndDocId, server);
		}
		else
		{
			if (base.Task.CurrentDocId != 0 || base.Task.GetBatches(base.Task.CurrentDocId).Count != 0)
			{
				return false;
			}
			ULS.SendTraceTag(1070050u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreTaskScheduler: Schedule run of {0}:{1} to move data from {2} to {3} on {4}.", base.Task.TaskType, base.Task.Parts[0], base.Task.SourceComponentId, base.Task.DestinationComponentId, server);
			base.Task.CreateBatch(0L, 1L, server);
		}
		return true;
	}

	public override string GetErrorMessageFromBatch(SearchApi.RefactoringTaskBatchInfo batch)
	{
		LinksStore linksStore = base.Task.SearchApplication.LinksStores[base.Task.SourceComponentId];
		LinksStore linksStore2 = base.Task.SearchApplication.LinksStores[base.Task.DestinationComponentId];
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LinksStoreRefactoringUnableToMoveData), linksStore.Name, linksStore2.Name, batch.lastErrorDescription, base.Task.TaskType.ToString(), base.Task.Parts[0]);
	}

	public static void GetInvertedTask(RefactoringTask task, out RefactoringTaskType taskType, out Guid sourceComponentId, out Guid destinationComponentId)
	{
		if (task.TaskType != RefactoringTaskType.LinksStoreMove && task.TaskType != RefactoringTaskType.LinksStoreSearchAnalyticsMove)
		{
			throw new ArgumentOutOfRangeException("task");
		}
		LinksStoreTaskScheduler linksStoreTaskScheduler = new LinksStoreTaskScheduler(task);
		linksStoreTaskScheduler.Refresh();
		taskType = task.TaskType;
		sourceComponentId = task.DestinationComponentId;
		destinationComponentId = task.SourceComponentId;
	}
}
