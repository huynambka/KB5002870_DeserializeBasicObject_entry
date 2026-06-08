using System;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Services.HealthCheck;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal interface IQueryExecutor
{
	IComponentHealthService HealthService { get; }

	string ConstellationName { get; set; }

	QueryResult ExecuteQuery(ExecuteQueryParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, IRefinerManager tango, EventTimer timer, RequestLoadMap loadMap, bool allowPartialResults, out ISecondPassDescription secondPhaseDescription);

	GraphQueryResult ExecuteGraphQuery(ExecuteGraphQueryParameters parameters, IIndexCellSelector indexCellSelector, IIndexCellSelection indexCells, TimeSpan timeout, List<long> validActorIds, RequestLoadMap loadMap);

	void SecondPass(ExecuteQueryParameters parameters, QueryResult targetResult, ISecondPassDescription description, TimeSpan timeout, IRefinerManager refinerHandler, EventTimer timer, IIndexCellSelection cellSelection, RequestLoadMap loadMap, bool allowPartialResults);

	QueryResult DescribeResults(DescribeResultsParameters parameters, ISecondPassDescription mergeDescription, TimeSpan timeout, EventTimer timer, IIndexCellSelection cellSelection, RequestLoadMap loadMap);

	TermFrequencies TermFrequencyLookup(DictionaryFrequencyParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, EventTimer timer, RequestLoadMap loadMap);

	DictionaryFrequencyResult DictionaryFrequencyLookup(DictionaryFrequencyParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, EventTimer timer, RequestLoadMap loadMap);

	IList<byte[]> TermStatisticsLookup(TermStatisticsParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, EventTimer timer, RequestLoadMap loadMap);

	QueryResult ExecuteWarmupQuery(ExecuteWarmupQueryParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, EventTimer timer, RequestLoadMap loadMap);

	IndexSystemQueryResult ExecuteIndexLookup(ExecuteQueryParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, IRefinerManager refinerHandler, EventTimer timer, RequestLoadMap loadMap, bool allowPartialResults, out ISecondPassDescription secondPhaseDescription);

	IndexSystemDocSumResult ExecuteDescribeResults(DescribeResultsParameters parameters, ISecondPassDescription mergeDescription, TimeSpan timeout, EventTimer timer, IIndexCellSelection cellSelection, RequestLoadMap loadMap);

	IndexSystemQueryResult ExecuteIndexWarmup(ExecuteWarmupQueryParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, EventTimer timer, RequestLoadMap loadMap);

	void SecondPass(ExecuteQueryParameters parameters, IndexSystemQueryResult targetResult, ISecondPassDescription description, TimeSpan timeout, IRefinerManager refinerHandler, EventTimer timer, IIndexCellSelection cellSelection, RequestLoadMap loadMap, bool allowPartialResults);
}
