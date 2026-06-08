using System;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.SearchCore.Indexes.FastServerIndex;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal abstract class QueryLookupBase<T> : ILookup<InternalResult<T>> where T : IPartialResults
{
	internal delegate InternalResult<T> ExecuteQueryDelegate(TimeSpan timeout, EventTimer timer, IIndexCellSelection cellSelection, DateTime firstPassStart, long newGenerationId, bool allowPartialResults = false);

	private readonly LogContext log;

	private readonly MarsQueryParameters parameters;

	private readonly IRefinerManager refinerHandler;

	private readonly IIndexCellSelector cellSelector;

	private readonly IQueryExecutor queryExecutor;

	private ExecuteQueryParameters queryParameters;

	private readonly RequestLoadMap loadMap;

	protected ExecuteQueryDelegate ExeucteQuery;

	public ExecuteQueryParameters Parameters => queryParameters;

	protected QueryLookupBase(MarsQueryParameters parameters, IRefinerManager refinerHandler, IIndexCellSelector cellSelector, IQueryExecutor queryExecutor, bool enableCompression, RequestLoadMap loadMap, LogContext log)
	{
		this.parameters = parameters;
		this.refinerHandler = refinerHandler;
		this.cellSelector = cellSelector;
		this.queryExecutor = queryExecutor;
		this.loadMap = loadMap;
		this.log = log;
		queryParameters = CreateExecuteQueryParameters(parameters, enableCompression);
	}

	public static ExecuteQueryParameters CreateExecuteQueryParameters(MarsQueryParameters parameters, bool enableCompression)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Invalid comparison between Unknown and I4
		int num = ((parameters.TotalRowsExactMinimum > parameters.TrimOffset + parameters.TrimHits) ? parameters.TotalRowsExactMinimum : (parameters.TrimOffset + parameters.TrimHits));
		ExecuteQueryParameters val = new ExecuteQueryParameters();
		((AbstractQueryParameters)val).CorrelationId = parameters.CorrelationId;
		((AbstractQueryParameters)val).TenantId = parameters.TenantId;
		((AbstractQueryParameters)val).QueryGeneration = GenerationId.op_Implicit(parameters.GenerationId);
		val.TrimHits = parameters.TrimHits;
		val.TotalRowsExactMinimum = num;
		val.TrimOffset = parameters.TrimOffset;
		val.SortSpecification = parameters.SortSpec;
		val.CollapseSpecification = parameters.CollapseSpecification;
		val.AggregationSpecification = string.Empty;
		val.RankingModelId = parameters.RankingModelId;
		val.EnableRankLog = parameters.RetrieveRankLog;
		((AbstractQueryParameters)val).RequestFields = parameters.DocSumFields;
		val.NeedCollapseCounts = parameters.DocSumFields != null && parameters.DocSumFields.Any(MarsLookupUtils.IsCollapseCounts);
		val.IndexScope = parameters.IndexScope;
		val.ForceEarlyDocSumsRetrieval = (parameters.Hints & 1) == 1;
		((AbstractQueryParameters)val).ExtendedPropertyBag = parameters.ExtendedPropertyBag;
		ExecuteQueryParameters val2 = val;
		if (enableCompression)
		{
			((AbstractQueryParameters)val2).Query = parameters.QueryTree;
		}
		else
		{
			((AbstractQueryParameters)val2).SerializedQuery = parameters.QueryTree;
		}
		return val2;
	}

	public InternalResult<T> Run(TimeSpan timeout, EventTimer timer)
	{
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		((AbstractQueryParameters)queryParameters).Timeout = timeout;
		long selectedGenerationId;
		bool isPartial;
		IIndexCellSelection indexCellSelection = cellSelector.Select(parameters.GenerationId, out selectedGenerationId, parameters.RoutingId, loadMap, parameters.AllowPartialResults, out isPartial);
		if (isPartial && indexCellSelection.Cells.Count == 1)
		{
			queryParameters.ForceEarlyDocSumsRetrieval = true;
		}
		parameters.GenerationId = selectedGenerationId;
		try
		{
			timer.StartCreateAggrSpec();
			if (!refinerHandler.SetRefinerSpecs(parameters.RefinerSpecs))
			{
				throw new ArgumentException("Unable to process refiner specification");
			}
			queryParameters.AggregationSpecification = refinerHandler.GetAggregationSpec();
			timer.StopCreateAggrSpec();
			DateTime utcNow = DateTime.UtcNow;
			timer.StartFirstPass();
			if (parameters.AllowPartialResults && indexCellSelection.Cells.Count == 0)
			{
				ULS.SendTraceTag(20321297u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query execution failed, partial results, no available cells", new object[0]));
				throw new EvaluationException("Query execution failed, partial results, no available cells");
			}
			InternalResult<T> internalResult = ExeucteQuery(timeout, timer, indexCellSelection, utcNow, selectedGenerationId, parameters.AllowPartialResults);
			if (isPartial)
			{
				T result = internalResult.Result;
				((IPartialResults)result).IsPartial = isPartial;
			}
			return internalResult;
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
			ULS.SendTraceTag(2741923u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query execution timed out: " + Logs.ExceptionInfo((Exception)ex3), new object[0]));
			throw new EvaluationException("Query execution timed out.", (Exception)ex3);
		}
		catch (Exception ex4)
		{
			TranslateAndRethrowException(ex4);
			ULS.SendTraceTag(2401174u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query execution failed: " + Logs.ExceptionInfo(ex4), new object[0]));
			return new InternalResult<T>(ex4);
		}
	}

	protected InternalResult<IndexSystemQueryResult> GetIndexSystemQueryResult(TimeSpan timeout, EventTimer timer, IIndexCellSelection cellSelection, DateTime firstPassStart, long newGenerationId, bool allowPartialResults)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		ISecondPassDescription secondPhaseDescription;
		IndexSystemQueryResult val = queryExecutor.ExecuteIndexLookup(queryParameters, cellSelection, timeout, refinerHandler, timer, loadMap, allowPartialResults, out secondPhaseDescription);
		timer.StopFirstPass();
		TimeSpan timeSpan = DateTime.UtcNow - firstPassStart;
		timeout -= ((timeSpan > timeout) ? timeout : timeSpan);
		bool flag = val.ResultSet.NumResults > 0;
		bool flag2 = secondPhaseDescription != null && secondPhaseDescription.IndexCellCount > 1;
		bool flag3 = parameters.DocSumFields != null && parameters.DocSumFields.Count > 0;
		bool flag4 = (parameters.Hints & 1) == 1;
		bool flag5 = secondPhaseDescription != null && secondPhaseDescription.AggregationSpecification != null;
		if (flag && ((flag2 && flag3 && !flag4) || flag5))
		{
			timer.StartSecondPass();
			queryExecutor.SecondPass(queryParameters, val, secondPhaseDescription, timeout, refinerHandler, timer, cellSelection, loadMap, allowPartialResults);
			timer.StopSecondPass();
		}
		val.GenerationIdUsed = newGenerationId;
		return new InternalResult<IndexSystemQueryResult>(val);
	}

	protected InternalResult<QueryResult> GetQueryResult(TimeSpan timeout, EventTimer timer, IIndexCellSelection cellSelection, DateTime firstPassStart, long newGenerationId, bool allowPartialResults)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		ISecondPassDescription secondPhaseDescription;
		QueryResult val = queryExecutor.ExecuteQuery(queryParameters, cellSelection, timeout, refinerHandler, timer, loadMap, allowPartialResults, out secondPhaseDescription);
		timer.StopFirstPass();
		TimeSpan timeSpan = DateTime.UtcNow - firstPassStart;
		timeout -= ((timeSpan > timeout) ? timeout : timeSpan);
		bool flag = val.ReturnedResults > 0;
		bool flag2 = cellSelector.IndexSystem.FragmentCount > 1;
		bool flag3 = parameters.DocSumFields != null && parameters.DocSumFields.Count > 0;
		bool flag4 = (parameters.Hints & 1) == 1;
		bool flag5 = secondPhaseDescription != null && secondPhaseDescription.AggregationSpecification != null;
		if (flag && ((flag2 && flag3 && !flag4) || flag5))
		{
			timer.StartSecondPass();
			queryExecutor.SecondPass(queryParameters, val, secondPhaseDescription, timeout, refinerHandler, timer, cellSelection, loadMap, allowPartialResults);
			timer.StopSecondPass();
		}
		val.GenerationIdUsed = newGenerationId;
		return new InternalResult<QueryResult>(val);
	}

	public void TranslateAndRethrowException(Exception e)
	{
		if (!(e is AggregateException ex))
		{
			return;
		}
		ex.Handle(delegate(Exception x)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected O, but got Unknown
			if (x is IndexLookupFailureOnSimpleModeException)
			{
				ApplicationSpecificEvaluationException ex2 = new ApplicationSpecificEvaluationException(x.Message, x);
				ex2.ExceptionDefinition = (ApplicationSpecificExceptionType)0;
				throw ex2;
			}
			return true;
		});
	}
}
