using System;
using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal interface IIndexSystemsQueryExecutor
{
	IndexSystemQueryResult ExecuteQuery(ExecuteQueryParameters parameters, IList<ConstellationInfo> targets, EventTimer timer, TimeSpan timeout, bool allowPartialResults, out ISecondPassDescription secondPassDescription);

	DictionaryFrequencyResult ExecuteTermFrequencyLookup(DictionaryFrequencyParameters parameters, IList<ConstellationInfo> targets, EventTimer timer, TimeSpan timeout);

	IList<byte[]> ExecuteGetTermStatistics(TermStatisticsParameters parameters, IList<ConstellationInfo> targets, EventTimer timer, TimeSpan timeout);

	GraphQueryResult ExecuteGraphQuery(ExecuteIndexSystemGraphQueryParameters parameters, IList<ConstellationInfo> targets, EventTimer timer, TimeSpan timeout);

	IndexSystemDocSumResult DescribeResults(ExecuteIndexSystemDescribeResultsParameters parameters, IList<ConstellationInfo> targets, EventTimer timer, TimeSpan timeout, bool allowPartialResults);

	IndexSystemQueryResult ExecuteWarmupQuery(ExecuteWarmupQueryParameters parameters, IList<ConstellationInfo> targets, EventTimer timer, TimeSpan timeout);

	void SecondPass(ExecuteQueryParameters parameters, IndexSystemQueryResult targetResults, ISecondPassDescription secondPassDescription, IList<ConstellationInfo> targets, EventTimer timer, TimeSpan timeout, bool allowPartialResults);
}
