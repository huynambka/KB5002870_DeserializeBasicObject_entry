using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class RebalancerConfiguration
{
	public static readonly string MoveThresholdPropertyName = "CrawlStoreImbalanceThreshold";

	public static readonly string MinImprovementPropertyName = "CrawlStoreMinimumImbalanceImprovement";

	public static readonly string MaxDocumentMovesPropertyName = "CrawlStoreMaximumRebalancingDocumentMoves";

	public static readonly string DocumentMovesPerSecondPropertyName = "CrawlStoreDocumentMovesPerSecond";

	public static readonly string MaxPartitionsToMoveOnRebalancingPropertyName = "MaxPartitionsToMoveOnRebalancing";

	public static readonly string MaxNumberOfDocsInPartitionToRebalancePropertyName = "MaxNumberOfDocsInPartitionToRebalance";

	public static readonly string RebalancingMoveOnlyNotDeletedPropertyName = "RebalancingMoveOnlyNotDeleted";

	public static readonly int DefaultMaxDocumentMoves = 30000000;

	public static readonly int DefaultStandardDeviationImbalanceThreshold = 1000000;

	public static readonly int DefaultMinimumDecreaseInStandardDeviation = 1;

	public static readonly int DefaultDocumentMovesPerSecond = 3000;

	public static readonly int AllPartitionsToMoveOnRebalancing = 0;

	public static readonly int NoLimitOnMaxNumberOfDocsInPartitionToRebalance = 0;

	public static readonly int DefaultRebalancingMoveOnlyNotDeletedEnabled = 1;

	public int MaxDocumentMoves;

	public int StandardDeviationImbalanceThreshold;

	public int MinimumDecreaseInStandardDeviation;

	public int EstimatedDocumentMovesPerSecond;

	public int MaxPartitionsToMoveOnRebalancing;

	public int MaxNumberOfDocsInPartitionToRebalance;

	public int RebalancingMoveOnlyNotDeleted;

	public static RebalancerConfiguration ReadFromRegistry(SearchServiceApplication ssa)
	{
		RebalancerConfiguration rebalancerConfiguration = new RebalancerConfiguration();
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(921747u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "RebalancerConfiguration.ReadFromRegistry: Null SSA was provided.  Returning default configuration.");
			return rebalancerConfiguration;
		}
		rebalancerConfiguration.MaxDocumentMoves = RebalancerUtil.GetPropertyWriteDefaultIfNotFound(ssa, MaxDocumentMovesPropertyName, DefaultMaxDocumentMoves);
		rebalancerConfiguration.MinimumDecreaseInStandardDeviation = RebalancerUtil.GetPropertyWriteDefaultIfNotFound(ssa, MinImprovementPropertyName, DefaultMinimumDecreaseInStandardDeviation);
		rebalancerConfiguration.StandardDeviationImbalanceThreshold = RebalancerUtil.GetPropertyWriteDefaultIfNotFound(ssa, MoveThresholdPropertyName, DefaultStandardDeviationImbalanceThreshold);
		rebalancerConfiguration.EstimatedDocumentMovesPerSecond = RebalancerUtil.GetPropertyWriteDefaultIfNotFound(ssa, DocumentMovesPerSecondPropertyName, DefaultDocumentMovesPerSecond);
		rebalancerConfiguration.MaxPartitionsToMoveOnRebalancing = RebalancerUtil.GetPropertyWriteDefaultIfNotFound(ssa, MaxPartitionsToMoveOnRebalancingPropertyName, AllPartitionsToMoveOnRebalancing);
		rebalancerConfiguration.MaxNumberOfDocsInPartitionToRebalance = RebalancerUtil.GetPropertyWriteDefaultIfNotFound(ssa, MaxNumberOfDocsInPartitionToRebalancePropertyName, NoLimitOnMaxNumberOfDocsInPartitionToRebalance);
		rebalancerConfiguration.RebalancingMoveOnlyNotDeleted = RebalancerUtil.GetPropertyWriteDefaultIfNotFound(ssa, RebalancingMoveOnlyNotDeletedPropertyName, DefaultRebalancingMoveOnlyNotDeletedEnabled);
		return rebalancerConfiguration;
	}
}
