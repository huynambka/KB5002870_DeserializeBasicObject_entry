using System;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal abstract class AbstractCacheWarmupLookup<T> : ILookup<InternalResult<T>>
{
	private readonly LogContext log;

	private readonly WarmupQueryParameters parameters;

	private readonly IIndexCellSelector cellSelector;

	private readonly IQueryExecutor queryExecutor;

	private readonly ExecuteWarmupQueryParameters queryParameters;

	private readonly RequestLoadMap loadMap;

	protected AbstractCacheWarmupLookup(WarmupQueryParameters parameters, IIndexCellSelector cellSelector, IQueryExecutor queryExecutor, bool enableCompression, RequestLoadMap loadMap, LogContext log)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		this.parameters = parameters;
		this.cellSelector = cellSelector;
		this.queryExecutor = queryExecutor;
		this.loadMap = loadMap;
		this.log = log;
		ExecuteWarmupQueryParameters val = new ExecuteWarmupQueryParameters();
		((AbstractQueryParameters)val).CorrelationId = parameters.CorrelationId;
		((AbstractQueryParameters)val).TenantId = parameters.TenantId;
		((AbstractQueryParameters)val).QueryGeneration = GenerationId.op_Implicit(parameters.GenerationId);
		val.WarmupSpecification = parameters.WarmupSpecification;
		val.IndexScope = parameters.IndexScope;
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

	public InternalResult<T> Run(TimeSpan timeout, EventTimer timer)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		((AbstractQueryParameters)queryParameters).Timeout = timeout;
		long selectedGenerationId;
		IIndexCellSelection cellSelection = cellSelector.Select(parameters.GenerationId, out selectedGenerationId, parameters.RoutingId, loadMap);
		parameters.GenerationId = selectedGenerationId;
		try
		{
			T result = ExecuteWarmupQuery(queryExecutor, queryParameters, cellSelection, timeout, timer, loadMap, selectedGenerationId);
			return new InternalResult<T>(result);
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
			ULS.SendTraceTag(5014497u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.FormatE("Warmup query execution timed out.", (Exception)ex3));
			throw new EvaluationException("Query execution timed out.", (Exception)ex3);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(5014498u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.FormatE("Warmup query execution failed.", ex4));
			return new InternalResult<T>(ex4);
		}
	}

	protected abstract T ExecuteWarmupQuery(IQueryExecutor queryExecutor, ExecuteWarmupQueryParameters executeWarmupQueryParameters, IIndexCellSelection cellSelection, TimeSpan timeout, EventTimer timer, RequestLoadMap loadMap, long newGenerationId);
}
