using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

internal abstract class RefactoringTaskScheduler
{
	private RefactoringTask task;

	protected List<SearchApi.RefactoringTaskBatchInfo> batches;

	public List<SearchApi.RefactoringTaskBatchInfo> Batches => batches;

	public RefactoringTask Task => task;

	public virtual Guid TargetDatabaseId
	{
		get
		{
			if (Task.DestinationComponentId != Guid.Empty)
			{
				return Task.DestinationComponentId;
			}
			return Task.SourceComponentId;
		}
	}

	public RefactoringTaskScheduler(RefactoringTask task)
	{
		this.task = task;
	}

	public abstract void Refresh();

	public abstract bool ScheduleNextBatchOn(string server);

	public abstract string GetErrorMessageFromBatch(SearchApi.RefactoringTaskBatchInfo batch);

	public static RefactoringTaskScheduler CreateScheduler(RefactoringTask task)
	{
		if (task.TaskType == RefactoringTaskType.LinksStoreMove || task.TaskType == RefactoringTaskType.LinksStoreSearchAnalyticsMove)
		{
			return new LinksStoreTaskScheduler(task);
		}
		throw new ArgumentOutOfRangeException("task");
	}
}
