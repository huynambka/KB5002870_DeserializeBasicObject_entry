namespace Microsoft.Office.Server.Search.Administration;

internal abstract class LinksStoreMoveTaskExecutor : RefactoringTaskExecutor
{
	internal enum MoveTaskType
	{
		Query,
		Blocks,
		Results,
		Clicks,
		Docs,
		SearchAnalytics,
		QueryRules,
		O14Clicks,
		SearchAlerts,
		BuzzCounts,
		Follows,
		Tags,
		Infeed,
		ContentPushMappingMap,
		ContentPushMappingAllocations,
		ContentPushStatus,
		ContentPushQueue
	}

	protected const int NumberOfBatchRetries = 20;

	protected SearchApi.RefactoringTaskBatchInfo batch;

	internal LinksStoreMoveTaskExecutor(SearchServiceApplication searchApp, RefactoringTask task)
		: base(searchApp, task)
	{
	}
}
