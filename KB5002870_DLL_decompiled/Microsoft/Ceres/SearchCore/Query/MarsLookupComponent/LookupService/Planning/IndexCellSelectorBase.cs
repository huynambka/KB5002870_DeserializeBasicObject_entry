using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;
using Microsoft.Ceres.SearchCore.Services;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;

internal abstract class IndexCellSelectorBase : IIndexCellSelector
{
	private readonly LogContext log = new LogContext(typeof(IndexCellSelectorBase));

	public IndexSystem IndexSystem { get; private set; }

	internal IndexCellSelectorBase(IndexSystem indexSystem)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		IndexSystem = indexSystem;
	}

	private void LogLoadMap(RequestLoadSummary summary)
	{
		ULS.SendTraceTag(7439812u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Request load map: {0}", new object[1] { (summary == null) ? "<null>" : summary.ToString() }));
	}

	public IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, RequestLoadMap loadMap)
	{
		bool isPartial;
		return Select(queryGenerationId, out selectedGenerationId, routingId, loadMap, allowPartialResults: false, out isPartial);
	}

	public IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, RequestLoadMap loadMap, bool allowPartialResults, out bool isPartial)
	{
		RequestLoadSummary requestLoadSummary = loadMap?.Summarize();
		LogLoadMap(requestLoadSummary);
		selectedGenerationId = SelectGeneration(queryGenerationId);
		return DoSelect(routingId, IndexSystem.Fragments, requestLoadSummary, allowPartialResults, out isPartial);
	}

	public IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, RequestLoadMap loadMap, params int[] fragments)
	{
		bool isPartial;
		return Select(queryGenerationId, out selectedGenerationId, routingId, allowPartialResults: false, out isPartial, loadMap, fragments);
	}

	public IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, bool allowPartialResults, out bool isPartial, RequestLoadMap loadMap, params int[] fragments)
	{
		RequestLoadSummary requestLoadSummary = loadMap?.Summarize();
		LogLoadMap(requestLoadSummary);
		selectedGenerationId = SelectGeneration(queryGenerationId);
		IEnumerable<IIndexFragment> source = from int i in fragments
			select IndexSystem.Fragments[i];
		return DoSelect(routingId, source.ToList(), requestLoadSummary, allowPartialResults, out isPartial);
	}

	private long SelectGeneration(long queryGenerationId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GenerationId latestGeneration = IndexSystem.LatestGeneration;
		long num = ((GenerationId)(ref latestGeneration)).AsInt64();
		if (queryGenerationId >= num)
		{
			return Math.Max(0L, num);
		}
		if (queryGenerationId < num - 10)
		{
			return Math.Max(0L, num - 10);
		}
		return Math.Max(0L, queryGenerationId);
	}

	protected internal abstract IIndexCellSelection DoSelect(string routingId, List<IIndexFragment> fragments, RequestLoadSummary loadSummary, bool allowPartialResults, out bool isPartial);
}
