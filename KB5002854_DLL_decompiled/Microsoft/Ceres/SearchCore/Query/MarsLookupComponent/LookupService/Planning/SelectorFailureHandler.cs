using System;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;

internal class SelectorFailureHandler : IIndexCellSelector
{
	private readonly IIndexCellSelector indexCellSelector;

	public IndexSystem IndexSystem => indexCellSelector.IndexSystem;

	public SelectorFailureHandler(IIndexCellSelector indexCellSelector)
	{
		this.indexCellSelector = indexCellSelector;
	}

	public IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, RequestLoadMap loadMap)
	{
		//IL_0014: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return indexCellSelector.Select(queryGenerationId, out selectedGenerationId, routingId, loadMap);
		}
		catch (EvaluationException ex)
		{
			EvaluationException ex2 = ex;
			throw new CannotPlanQueryException((Exception)(object)ex2);
		}
	}

	public IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, RequestLoadMap loadMap, bool allowPartialResults, out bool isPartial)
	{
		//IL_0018: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return indexCellSelector.Select(queryGenerationId, out selectedGenerationId, routingId, loadMap, allowPartialResults, out isPartial);
		}
		catch (EvaluationException ex)
		{
			EvaluationException ex2 = ex;
			throw new CannotPlanQueryException((Exception)(object)ex2);
		}
	}

	public IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, RequestLoadMap loadMap, params int[] fragments)
	{
		//IL_0016: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return indexCellSelector.Select(queryGenerationId, out selectedGenerationId, routingId, loadMap, fragments);
		}
		catch (EvaluationException ex)
		{
			EvaluationException ex2 = ex;
			throw new CannotPlanQueryException((Exception)(object)ex2);
		}
	}

	public IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, bool allowPartialResults, out bool isPartial, RequestLoadMap loadMap, params int[] fragments)
	{
		//IL_001a: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return indexCellSelector.Select(queryGenerationId, out selectedGenerationId, routingId, allowPartialResults, out isPartial, loadMap, fragments);
		}
		catch (EvaluationException ex)
		{
			EvaluationException ex2 = ex;
			throw new CannotPlanQueryException((Exception)(object)ex2);
		}
	}
}
