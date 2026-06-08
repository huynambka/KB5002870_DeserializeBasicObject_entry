using System;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class GraphQueryLookup : ILookup<InternalResult<GraphQueryResult>>
{
	private static readonly LogContext log = GraphLookupOperator.LogContext;

	private readonly GraphQueryParameters parameters;

	private readonly IIndexCellSelector cellSelector;

	private readonly IQueryExecutor queryExecutor;

	private readonly ExecuteGraphQueryParameters queryParameters;

	private readonly RequestLoadMap loadMap;

	public GraphQueryLookup(GraphQueryParameters parameters, IIndexCellSelector cellSelector, IQueryExecutor queryExecutor, bool enableCompression, RequestLoadMap loadMap)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		this.parameters = parameters;
		this.cellSelector = cellSelector;
		this.queryExecutor = queryExecutor;
		this.loadMap = loadMap;
		ExecuteGraphQueryParameters val = new ExecuteGraphQueryParameters();
		((AbstractQueryParameters)val).CorrelationId = parameters.CorrelationId;
		((AbstractQueryParameters)val).TenantId = parameters.TenantId;
		((AbstractQueryParameters)val).QueryGeneration = GenerationId.op_Implicit(parameters.GenerationId);
		val.UserId = parameters.UserId;
		((AbstractQueryParameters)val).ExtendedPropertyBag = parameters.ExtendedPropertyBag;
		queryParameters = val;
		if (enableCompression)
		{
			((AbstractQueryParameters)queryParameters).Query = parameters.QueryTree;
		}
		else
		{
			((AbstractQueryParameters)queryParameters).SerializedQuery = parameters.QueryTree;
		}
	}

	public InternalResult<GraphQueryResult> Run(TimeSpan timeout, EventTimer timer)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		((AbstractQueryParameters)queryParameters).Timeout = timeout;
		long selectedGenerationId;
		IIndexCellSelection indexCells = cellSelector.Select(parameters.GenerationId, out selectedGenerationId, parameters.RoutingId, loadMap);
		parameters.GenerationId = selectedGenerationId;
		try
		{
			GraphQueryResult val = queryExecutor.ExecuteGraphQuery(queryParameters, cellSelector, indexCells, timeout, parameters.ValidActorIds, loadMap);
			val.GenerationIdUsed = selectedGenerationId;
			return new InternalResult<GraphQueryResult>(val);
		}
		catch (ThreadAbortException)
		{
			return null;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (TimeoutException ex3)
		{
			ULS.SendTraceTag(3437910u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query execution timed out: " + Logs.ExceptionInfo((Exception)ex3), new object[0]));
			throw new EvaluationException("Query execution timed out.", (Exception)ex3);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(3437911u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query execution failed: " + Logs.ExceptionInfo(ex4), new object[0]));
			return new InternalResult<GraphQueryResult>(ex4);
		}
	}
}
