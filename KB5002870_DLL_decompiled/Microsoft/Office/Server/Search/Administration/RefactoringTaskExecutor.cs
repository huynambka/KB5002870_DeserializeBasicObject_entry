using System;

namespace Microsoft.Office.Server.Search.Administration;

internal abstract class RefactoringTaskExecutor
{
	private SearchServiceApplication searchApp;

	private RefactoringTask task;

	public SearchServiceApplication SearchApplication
	{
		get
		{
			return searchApp;
		}
		set
		{
			searchApp = value;
		}
	}

	public RefactoringTask Task => task;

	internal RefactoringTaskExecutor(SearchServiceApplication searchApp, RefactoringTask task)
	{
		this.searchApp = searchApp;
		this.task = task;
	}

	public abstract void ExecuteBatch(SearchApi.RefactoringTaskBatchInfo batch);

	public static RefactoringTaskExecutor CreateExecutor(SearchServiceApplication searchApp, RefactoringTask task)
	{
		if (task.TaskType == RefactoringTaskType.LinksStoreMove)
		{
			return new LinksStoreQLogMoveTaskExecutor(searchApp, task);
		}
		if (task.TaskType == RefactoringTaskType.LinksStoreSearchAnalyticsMove)
		{
			return new LinksStoreSearchAnalyticsMoveTaskExecutor(searchApp, task);
		}
		throw new ArgumentOutOfRangeException("task");
	}
}
