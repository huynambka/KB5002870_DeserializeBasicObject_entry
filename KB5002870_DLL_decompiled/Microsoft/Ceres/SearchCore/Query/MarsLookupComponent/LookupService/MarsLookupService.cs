using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.HealthCheck;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.Monitoring;
using Microsoft.Ceres.Monitoring.Query.MarsLookupService;
using Microsoft.Ceres.Monitoring.Query.MarsLookupService.Log;
using Microsoft.Ceres.Monitoring.Query.MarsLookupService.Reliability;
using Microsoft.Ceres.SearchCore.GraphModel;
using Microsoft.Ceres.SearchCore.GraphQueryModel;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Ceres.SearchCore.Utils;
using Microsoft.Fast.DescriptiveMonitoring.Bootstrap.Reliability;
using Microsoft.Fast.DescriptiveMonitoring.Events;
using no.fast.cheetah;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal sealed class MarsLookupService : IMarsLookupService, IIndexSystemLookupService
{
	private sealed class RoutingServiceMutex
	{
	}

	private const string RefinerSpecProperty = "refinerSpec";

	private const string RetrieveRankLogProperty = "retrieveRankLog";

	private const string RoutingIdProperty = "routingId";

	private const string AllowPartialResultsProperty = "AllowPartialResults";

	private const int minimumQueryCompressionSize = 1000;

	private static readonly LogContext log = new LogContext(typeof(MarsLookupService));

	private readonly IQueryExecutor queryExecutor;

	private IIndexSystemsQueryExecutor indexSystemsQueryExecutor;

	private readonly TangoManager tangoManager = new TangoManager();

	private volatile QuerySystemState querySystemState;

	private readonly int queryRetries;

	private readonly int maxHits;

	private readonly string nodeName;

	private readonly Guid applicationId;

	private readonly IRegistryWrapper wrapper;

	private readonly int dispatchUlsHandle;

	private readonly object monitorWriteLock = new object();

	private MarsLookupServiceMonitoringContext monitoringContext;

	private IQueryRoutingService queryRoutingService;

	private readonly RoutingServiceMutex routingServiceMutex = new RoutingServiceMutex();

	public IComponentHealthService HealthService => queryExecutor.HealthService;

	internal int MinimumQueryCompressionSize => 1000;

	private bool EnableCompression => true;

	public MarsLookupService(IQueryExecutor queryExecutor, IIndexSystemsQueryExecutor indexSystemsQueryExecutor, int queryRetries, int maxHits, string nodeName, Guid applicationId, IRegistryWrapper wrapper, QueryRoutingService queryRoutingService)
	{
		this.queryExecutor = queryExecutor;
		this.indexSystemsQueryExecutor = indexSystemsQueryExecutor;
		this.queryRetries = queryRetries;
		this.maxHits = maxHits;
		this.nodeName = nodeName;
		this.applicationId = applicationId;
		this.wrapper = wrapper;
		this.queryRoutingService = (IQueryRoutingService)(object)queryRoutingService;
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-842748296)))
		{
			InitializeMonitor();
		}
		dispatchUlsHandle = ULS.PerfmonInstanceCreate((POIDBase)(object)POID.SearchCounterSet_Query, nodeName + ".MultiLevelDispatch");
	}

	internal QuerySystemState GetQuerySystemState()
	{
		return querySystemState;
	}

	internal void SwitchSystemState(QuerySystemState newState)
	{
		tangoManager.SchemaUpdated(newState.SchemaCatalog);
		querySystemState = newState;
	}

	public void UpdateRoutingService(IQueryRoutingService routingService)
	{
		queryRoutingService = routingService;
	}

	public QueryResult ExecuteWarmupQuery(byte[] queryTree, long? inputGenerationId, Guid tenantId, Guid partitionKey, Guid correlationId, string routingId, string indexSystemName, int warmupSpecification, string indexScope, TimeSpan timeout)
	{
		return ExecuteWarmupQueryWithPropertyBag(queryTree, inputGenerationId, tenantId, partitionKey, correlationId, routingId, indexSystemName, warmupSpecification, indexScope, timeout, null);
	}

	public QueryResult ExecuteWarmupQueryWithPropertyBag(byte[] queryTree, long? inputGenerationId, Guid tenantId, Guid partitionKey, Guid correlationId, string routingId, string indexSystemName, int warmupSpecification, string indexScope, TimeSpan timeout, IDictionary<string, object> extendedPropertyBag)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		bool isFanout = false;
		if (TryMultiLevelDispatchRequest(tenantId, partitionKey, "WarmupQuery", graphRequest: false, (IList<ConstellationInfo> x) => ExecuteMultiLevelDispatchWarmupQuery(queryTree, inputGenerationId, tenantId, correlationId, routingId, warmupSpecification, indexScope, timeout, extendedPropertyBag, x), out var result, out isFanout))
		{
			return result;
		}
		QuerySystemState querySystemState = this.querySystemState;
		EventTimer timer = new EventTimer(applicationId, nodeName, correlationId, EventTimer.Type.Query, querySystemState.GetUlsHandle(indexSystemName));
		IIndexCellSelector indexCellSelector = querySystemState.GetIndexCellSelector(indexSystemName, null);
		RequestLoadMap requestLoadMap = querySystemState.GetRequestLoadMap(indexSystemName);
		long num;
		if (inputGenerationId.HasValue)
		{
			num = inputGenerationId.Value;
		}
		else
		{
			GenerationId last = GenerationId.Last;
			num = ((GenerationId)(ref last)).AsInt64();
		}
		long generationId = num;
		WarmupQueryParameters parameters = new WarmupQueryParameters(queryTree, generationId, routingId, tenantId, correlationId, warmupSpecification, indexScope, extendedPropertyBag);
		CacheWarmupLookup lookup = new CacheWarmupLookup(parameters, indexCellSelector, queryExecutor, EnableCompression, requestLoadMap);
		return PerformLookup<InternalResult<QueryResult>, QueryResult>(lookup, "Cache warmup lookup", queryRetries, timeout, timer, topLevel: true);
	}

	private QueryResult ExecuteMultiLevelDispatchWarmupQuery(byte[] queryTree, long? inputGenerationId, Guid tenantId, Guid correlationId, string routingId, int warmupSpecification, string indexScope, TimeSpan timeout, IDictionary<string, object> extendedPropertyBag, IList<ConstellationInfo> targets)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		EventTimer eventTimer = new EventTimer(applicationId, nodeName, correlationId, EventTimer.Type.Query, dispatchUlsHandle);
		long num;
		if (inputGenerationId.HasValue)
		{
			num = inputGenerationId.Value;
		}
		else
		{
			GenerationId last = GenerationId.Last;
			num = ((GenerationId)(ref last)).AsInt64();
		}
		long num2 = num;
		if (extendedPropertyBag == null)
		{
			extendedPropertyBag = new Dictionary<string, object>();
		}
		extendedPropertyBag["routingId"] = routingId;
		ExecuteWarmupQueryParameters val = new ExecuteWarmupQueryParameters();
		((AbstractQueryParameters)val).CorrelationId = correlationId;
		val.IndexScope = indexScope;
		((AbstractQueryParameters)val).Query = queryTree;
		((AbstractQueryParameters)val).QueryGeneration = new GenerationId(num2);
		((AbstractQueryParameters)val).TenantId = tenantId;
		((AbstractQueryParameters)val).Timeout = timeout;
		val.WarmupSpecification = warmupSpecification;
		((AbstractQueryParameters)val).ExtendedPropertyBag = extendedPropertyBag;
		ExecuteWarmupQueryParameters parameters = val;
		IndexSystemQueryResult indexSystemQueryResult = indexSystemsQueryExecutor.ExecuteWarmupQuery(parameters, targets, eventTimer, timeout);
		return QueryExecutor.BuildQueryResult(indexSystemQueryResult, null, eventTimer, null, (IList<FieldSpec>)(object)new FieldSpec[0], enableRankLog: false);
	}

	public QueryResult ExecuteQuery(byte[] queryTree, long? inputGenerationId, Guid tenantId, Guid partitionKey, Guid correlationId, string routingId, int trimHits, int trimOffset, string rankingModelId, IList<FieldSpec> fieldSpecs, string sortSpec, IEnumerable<string> refinerSpecs, string indexSystemName, string collapseSpecification, int totalRowsExactMinimum, TimeSpan timeout, string indexScope, QueryHints hints, bool allowPartialResults)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		return ExecuteQueryWithPropertyBag(queryTree, inputGenerationId, tenantId, partitionKey, correlationId, routingId, trimHits, trimOffset, rankingModelId, fieldSpecs, sortSpec, refinerSpecs, indexSystemName, collapseSpecification, totalRowsExactMinimum, timeout, indexScope, hints, null, allowPartialResults);
	}

	internal QueryResult ExecuteMultiLevelDispatchQuery(byte[] queryTree, long? inputGenerationId, Guid tenantId, Guid correlationId, string routingId, int trimHits, int trimOffset, string rankingModelId, IList<FieldSpec> fieldSpecs, string sortSpec, IEnumerable<string> refinerSpecs, string indexSystemName, string collapseSpecification, int totalRowsExactMinimum, TimeSpan timeout, string indexScope, QueryHints hints, bool allowPartialResults, IDictionary<string, object> extendedPropertyBag, IList<ConstellationInfo> targets)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		EventTimer timer = new EventTimer(applicationId, nodeName, correlationId, EventTimer.Type.Query, dispatchUlsHandle);
		timer.Start();
		long num;
		if (inputGenerationId.HasValue)
		{
			num = inputGenerationId.Value;
		}
		else
		{
			GenerationId last = GenerationId.Last;
			num = ((GenerationId)(ref last)).AsInt64();
		}
		long generationId = num;
		List<string> list = ((refinerSpecs == null) ? null : new List<string>(refinerSpecs));
		bool rankLogRequested;
		IList<FieldSpec> list2 = ExtractDocSumFields(fieldSpecs, out rankLogRequested);
		if (extendedPropertyBag == null)
		{
			extendedPropertyBag = new Dictionary<string, object>();
		}
		MarsQueryParameters marsQueryParameters = new MarsQueryParameters(queryTree, generationId, routingId, Math.Min(trimHits, maxHits), trimOffset, rankingModelId, rankLogRequested, list2, sortSpec, list, tenantId, correlationId, collapseSpecification, totalRowsExactMinimum, indexScope, allowPartialResults, hints, extendedPropertyBag);
		if (refinerSpecs != null)
		{
			extendedPropertyBag["refinerSpec"] = list.ToList();
		}
		if (rankLogRequested)
		{
			extendedPropertyBag["retrieveRankLog"] = true;
		}
		extendedPropertyBag["routingId"] = routingId;
		using RefinerManager refinerManager = new RefinerManager(tangoManager);
		ExecuteQueryParameters parameters = QueryLookupBase<QueryResult>.CreateExecuteQueryParameters(marsQueryParameters, EnableCompression && queryTree.Length > MinimumQueryCompressionSize);
		refinerManager.SetRefinerSpecs(list);
		ISecondPassDescription secondPassDescription;
		IndexSystemQueryResult val = indexSystemsQueryExecutor.ExecuteQuery(parameters, targets, timer, timeout, allowPartialResults, out secondPassDescription);
		timer.Stop();
		QueryResult result = QueryExecutor.BuildQueryResult(val, refinerManager, timer, secondPassDescription, marsQueryParameters.DocSumFields, marsQueryParameters.RetrieveRankLog);
		bool flag = secondPassDescription != null && secondPassDescription.AggregationSpecification != null;
		bool flag2 = secondPassDescription != null && val.DocSums == null && list2 != null && list2.Count > 0;
		if (flag || flag2)
		{
			indexSystemsQueryExecutor.SecondPass(parameters, val, secondPassDescription, targets, timer, timeout, allowPartialResults);
			if (flag2)
			{
				ResultUtils.LoadSecondPassResults(result, val.DocSums, list2);
			}
			if (flag)
			{
				ResultUtils.LoadRefiners(result, refinerManager, val.AggregationBlobs, ref timer);
			}
		}
		if (rankLogRequested)
		{
			RepairFieldResults(fieldSpecs, result);
		}
		return result;
	}

	public QueryResult ExecuteQueryWithPropertyBag(byte[] queryTree, long? inputGenerationId, Guid tenantId, Guid partitionKey, Guid correlationId, string routingId, int trimHits, int trimOffset, string rankingModelId, IList<FieldSpec> fieldSpecs, string sortSpec, IEnumerable<string> refinerSpecs, string indexSystemName, string collapseSpecification, int totalRowsExactMinimum, TimeSpan timeout, string indexScope, QueryHints hints, IDictionary<string, object> extendedPropertyBag, bool allowPartialResults)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		return ExecuteQueryOnIndexComponent(queryTree, inputGenerationId, tenantId, partitionKey, correlationId, routingId, trimHits, trimOffset, rankingModelId, fieldSpecs, sortSpec, refinerSpecs, indexSystemName, collapseSpecification, totalRowsExactMinimum, timeout, indexScope, hints, extendedPropertyBag, allowPartialResults, null);
	}

	public QueryResult ExecuteQueryOnIndexComponent(byte[] queryTree, long? inputGenerationId, Guid tenantId, Guid partitionKey, Guid correlationId, string routingId, int trimHits, int trimOffset, string rankingModelId, IList<FieldSpec> fieldSpecs, string sortSpec, IEnumerable<string> refinerSpecs, string indexSystemName, string collapseSpecification, int totalRowsExactMinimum, TimeSpan timeout, string indexScope, QueryHints hints, IDictionary<string, object> extendedPropertyBag, bool allowPartialResults, string indexComponentName)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		return DoExecuteQuery(queryTree, inputGenerationId, tenantId, partitionKey, correlationId, routingId, trimHits, trimOffset, rankingModelId, fieldSpecs, sortSpec, refinerSpecs, indexSystemName, collapseSpecification, totalRowsExactMinimum, timeout, indexScope, hints, extendedPropertyBag, allowPartialResults, indexComponentName);
	}

	private QueryResult DoExecuteQuery(byte[] queryTree, long? inputGenerationId, Guid tenantId, Guid partitionKey, Guid correlationId, string routingId, int trimHits, int trimOffset, string rankingModelId, IList<FieldSpec> fieldSpecs, string sortSpec, IEnumerable<string> refinerSpecs, string indexSystemName, string collapseSpecification, int totalRowsExactMinimum, TimeSpan timeout, string indexScope, QueryHints hints, IDictionary<string, object> extendedPropertyBag, bool allowPartialResults, string indexComponentName)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-842748296)))
		{
			return ExecuteQueryWithInstrumentationScope(queryTree, inputGenerationId, tenantId, partitionKey, correlationId, routingId, trimHits, trimOffset, rankingModelId, fieldSpecs, sortSpec, refinerSpecs, indexSystemName, collapseSpecification, totalRowsExactMinimum, timeout, indexScope, hints, extendedPropertyBag, allowPartialResults, indexComponentName);
		}
		string operation = "Query";
		bool isFanout = false;
		if (TryMultiLevelDispatchRequest(tenantId, partitionKey, operation, graphRequest: false, (IList<ConstellationInfo> x) => ExecuteMultiLevelDispatchQuery(queryTree, inputGenerationId, tenantId, correlationId, routingId, trimHits, trimOffset, rankingModelId, fieldSpecs, sortSpec, refinerSpecs, indexSystemName, collapseSpecification, totalRowsExactMinimum, timeout, indexScope, hints, allowPartialResults, extendedPropertyBag, x), out var result, out isFanout))
		{
			return result;
		}
		QuerySystemState querySystemState = this.querySystemState;
		EventTimer eventTimer = new EventTimer(applicationId, nodeName, correlationId, EventTimer.Type.Query, querySystemState.GetUlsHandle(indexSystemName));
		eventTimer.Start();
		IIndexCellSelector indexCellSelector = querySystemState.GetIndexCellSelector(indexSystemName, indexComponentName);
		RequestLoadMap requestLoadMap = querySystemState.GetRequestLoadMap(indexSystemName);
		long num;
		if (inputGenerationId.HasValue)
		{
			num = inputGenerationId.Value;
		}
		else
		{
			GenerationId last = GenerationId.Last;
			num = ((GenerationId)(ref last)).AsInt64();
		}
		long generationId = num;
		bool rankLogRequested;
		IList<FieldSpec> list = ExtractDocSumFields(fieldSpecs, out rankLogRequested);
		AddPhysicalFieldNames(list, indexSystemName, querySystemState.SchemaCatalog);
		MarsQueryParameters parameters = new MarsQueryParameters(queryTree, generationId, routingId, Math.Min(trimHits, maxHits), trimOffset, rankingModelId, rankLogRequested, list, sortSpec, refinerSpecs, tenantId, correlationId, collapseSpecification, totalRowsExactMinimum, indexScope, allowPartialResults, hints, extendedPropertyBag);
		using RefinerManager refinerHandler = new RefinerManager(tangoManager);
		QueryLookup lookup = new QueryLookup(parameters, refinerHandler, indexCellSelector, queryExecutor, EnableCompression && queryTree.Length > MinimumQueryCompressionSize, requestLoadMap);
		QueryResult result2 = PerformLookup<InternalResult<QueryResult>, QueryResult>(lookup, "Query lookup", queryRetries, timeout, eventTimer, topLevel: true);
		eventTimer.Stop();
		if (rankLogRequested)
		{
			RepairFieldResults(fieldSpecs, result2);
		}
		return result2;
	}

	public GraphQueryResult ExecuteGraphQuery(byte[] queryTree, long? inputGenerationId, Guid tenantId, Guid partitionKey, Guid correlationId, string indexSystemName, long userId, string routingId, TimeSpan timeout, List<long> validActorIds)
	{
		return ExecuteGraphQueryWithPropertyBag(queryTree, inputGenerationId, tenantId, partitionKey, correlationId, indexSystemName, userId, routingId, timeout, validActorIds, null);
	}

	public GraphQueryResult ExecuteGraphQueryWithPropertyBag(byte[] queryTree, long? inputGenerationId, Guid tenantId, Guid partitionKey, Guid correlationId, string indexSystemName, long userId, string routingId, TimeSpan timeout, List<long> validActorIds, IDictionary<string, object> extendedPropertyBag)
	{
		return ExecuteGraphQueryOnIndexComponent(queryTree, inputGenerationId, tenantId, partitionKey, correlationId, indexSystemName, userId, routingId, timeout, validActorIds, extendedPropertyBag, null);
	}

	public GraphQueryResult ExecuteGraphQueryOnIndexComponent(byte[] queryTree, long? inputGenerationId, Guid tenantId, Guid partitionKey, Guid correlationId, string indexSystemName, long userId, string routingId, TimeSpan timeout, List<long> validActorIds, IDictionary<string, object> extendedPropertyBag, string indexComponentName)
	{
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-842748296)))
		{
			return ExecuteGraphQueryWithInstrumentationScope(queryTree, inputGenerationId, tenantId, partitionKey, correlationId, indexSystemName, userId, routingId, timeout, validActorIds, extendedPropertyBag, indexComponentName);
		}
		string operation = "GraphQuery";
		bool isFanout = false;
		if (TryMultiLevelDispatchRequest(tenantId, partitionKey, operation, graphRequest: true, (IList<ConstellationInfo> x) => ExecuteMultiLevelDispatchGraphQuery(queryTree, inputGenerationId, tenantId, correlationId, indexSystemName, userId, routingId, timeout, validActorIds, extendedPropertyBag, x), out var result, out isFanout))
		{
			return result;
		}
		return DoGraphQuery(queryTree, inputGenerationId, tenantId, correlationId, indexSystemName, userId, routingId, timeout, validActorIds, extendedPropertyBag, wrapEvaluationExceptions: false, topLevel: true, indexComponentName);
	}

	private QueryResult ExecuteQueryWithInstrumentationScope(byte[] queryTree, long? inputGenerationId, Guid tenantId, Guid partitionKey, Guid correlationId, string routingId, int trimHits, int trimOffset, string rankingModelId, IList<FieldSpec> fieldSpecs, string sortSpec, IEnumerable<string> refinerSpecs, string indexSystemName, string collapseSpecification, int totalRowsExactMinimum, TimeSpan timeout, string indexScope, QueryHints hints, IDictionary<string, object> extendedPropertyBag, bool allowPartialResults, string indexComponentName)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		InitializeMonitor();
		MarsLookupServiceEvent mdsEvent = new MarsLookupServiceEvent();
		bool isFanout = false;
		bool isSuccessful = true;
		string operation = "Query";
		bool isPartial = false;
		string clientType = string.Empty;
		string clientFunction = string.Empty;
		if (extendedPropertyBag != null)
		{
			if (extendedPropertyBag.TryGetValue(ExtendedPropertyDefinitions.ClientTypePropertyName, out var value))
			{
				clientType = value as string;
			}
			value = null;
			if (extendedPropertyBag.TryGetValue(ExtendedPropertyDefinitions.ClientFunctionPropertyName, out value))
			{
				clientFunction = value as string;
			}
		}
		Exception exception = null;
		Stopwatch stopwatch = new Stopwatch();
		BootstrapReliabilityMonitor val = ((CeresMonitoringContextBase<MarsLookupServiceQueryReliabilityCategory>)(object)monitoringContext).Reliability.MarsLookupServiceQueryScenario.StartMonitor();
		try
		{
			try
			{
				stopwatch.Start();
				if (TryMultiLevelDispatchRequest(tenantId, partitionKey, operation, graphRequest: false, (IList<ConstellationInfo> x) => ExecuteMultiLevelDispatchQuery(queryTree, inputGenerationId, tenantId, correlationId, routingId, trimHits, trimOffset, rankingModelId, fieldSpecs, sortSpec, refinerSpecs, indexSystemName, collapseSpecification, totalRowsExactMinimum, timeout, indexScope, hints, allowPartialResults, extendedPropertyBag, x), out var result, out isFanout, forceFanout: false, mdsEvent))
				{
					isPartial = result != null && result.IsPartial;
					return result;
				}
				QuerySystemState querySystemState = this.querySystemState;
				EventTimer eventTimer = new EventTimer(applicationId, nodeName, correlationId, EventTimer.Type.Query, querySystemState.GetUlsHandle(indexSystemName));
				eventTimer.Start();
				IIndexCellSelector indexCellSelector = querySystemState.GetIndexCellSelector(indexSystemName, indexComponentName);
				RequestLoadMap requestLoadMap = querySystemState.GetRequestLoadMap(indexSystemName);
				long num;
				if (inputGenerationId.HasValue)
				{
					num = inputGenerationId.Value;
				}
				else
				{
					GenerationId last = GenerationId.Last;
					num = ((GenerationId)(ref last)).AsInt64();
				}
				long generationId = num;
				bool rankLogRequested;
				IList<FieldSpec> list = ExtractDocSumFields(fieldSpecs, out rankLogRequested);
				AddPhysicalFieldNames(list, indexSystemName, querySystemState.SchemaCatalog);
				MarsQueryParameters parameters = new MarsQueryParameters(queryTree, generationId, routingId, Math.Min(trimHits, maxHits), trimOffset, rankingModelId, rankLogRequested, list, sortSpec, refinerSpecs, tenantId, correlationId, collapseSpecification, totalRowsExactMinimum, indexScope, allowPartialResults, hints, extendedPropertyBag);
				using RefinerManager refinerHandler = new RefinerManager(tangoManager);
				QueryLookup lookup = new QueryLookup(parameters, refinerHandler, indexCellSelector, queryExecutor, EnableCompression && queryTree.Length > MinimumQueryCompressionSize, requestLoadMap);
				QueryResult result2 = PerformLookup<InternalResult<QueryResult>, QueryResult>(lookup, "Query lookup", queryRetries, timeout, eventTimer, topLevel: true);
				eventTimer.Stop();
				if (rankLogRequested)
				{
					RepairFieldResults(fieldSpecs, result2);
				}
				return result2;
			}
			catch (Exception ex)
			{
				isSuccessful = false;
				exception = ex;
				throw Extensions.PreserveStackTrace(ex);
			}
			finally
			{
				stopwatch.Stop();
				LogDiagnostics(val, monitoringContext.MarsLookupServiceLog, mdsEvent, correlationId, tenantId, operation, stopwatch.ElapsedMilliseconds, isSuccessful, isFanout, isPartial, exception, clientType, clientFunction);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private GraphQueryResult ExecuteGraphQueryWithInstrumentationScope(byte[] queryTree, long? inputGenerationId, Guid tenantId, Guid partitionKey, Guid correlationId, string indexSystemName, long userId, string routingId, TimeSpan timeout, List<long> validActorIds, IDictionary<string, object> extendedPropertyBag, string indexComponentName)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		InitializeMonitor();
		MarsLookupServiceEvent mdsEvent = new MarsLookupServiceEvent();
		string operation = "GraphQuery";
		bool isFanout = false;
		bool isSuccessful = true;
		string clientType = string.Empty;
		string clientFunction = string.Empty;
		if (extendedPropertyBag != null)
		{
			if (extendedPropertyBag.TryGetValue(ExtendedPropertyDefinitions.ClientTypePropertyName, out var value))
			{
				clientType = value as string;
			}
			value = null;
			if (extendedPropertyBag.TryGetValue(ExtendedPropertyDefinitions.ClientFunctionPropertyName, out value))
			{
				clientFunction = value as string;
			}
		}
		Exception exception = null;
		Stopwatch stopwatch = new Stopwatch();
		BootstrapReliabilityMonitor val = ((CeresMonitoringContextBase<MarsLookupServiceQueryReliabilityCategory>)(object)monitoringContext).Reliability.MarsLookupServiceGraphQueryScenario.StartMonitor();
		try
		{
			try
			{
				stopwatch.Start();
				if (TryMultiLevelDispatchRequest(tenantId, partitionKey, operation, graphRequest: true, (IList<ConstellationInfo> x) => ExecuteMultiLevelDispatchGraphQuery(queryTree, inputGenerationId, tenantId, correlationId, indexSystemName, userId, routingId, timeout, validActorIds, extendedPropertyBag, x), out var result, out isFanout, forceFanout: false, mdsEvent))
				{
					return result;
				}
				return DoGraphQuery(queryTree, inputGenerationId, tenantId, correlationId, indexSystemName, userId, routingId, timeout, validActorIds, extendedPropertyBag, wrapEvaluationExceptions: false, topLevel: true, indexComponentName);
			}
			catch (Exception ex)
			{
				isSuccessful = false;
				exception = ex;
				throw Extensions.PreserveStackTrace(ex);
			}
			finally
			{
				stopwatch.Stop();
				LogDiagnostics(val, monitoringContext.MarsLookupServiceLog, mdsEvent, correlationId, tenantId, operation, stopwatch.ElapsedMilliseconds, isSuccessful, isFanout, isPartial: false, exception, clientType, clientFunction);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void InitializeMonitor()
	{
		if (monitoringContext != null)
		{
			return;
		}
		lock (monitorWriteLock)
		{
			if (monitoringContext == null)
			{
				monitoringContext = CeresMonitoringContextFactory.GetContext<MarsLookupServiceMonitoringContext>();
			}
		}
	}

	private void LogDiagnostics(BootstrapReliabilityMonitor monitor, MarsLookupServiceLog mdsLog, MarsLookupServiceEvent mdsEvent, Guid correlationId, Guid tenantId, string operation, long duration, bool isSuccessful, bool isFanout, bool isPartial, Exception exception, string clientType, string clientFunction)
	{
		mdsEvent.Constellation = queryExecutor.ConstellationName;
		mdsEvent.Node = nodeName;
		mdsEvent.CorrelationId = correlationId.ToString();
		mdsEvent.TenantId = tenantId.ToString();
		mdsEvent.OperationType = operation;
		mdsEvent.DispatchLatency = duration;
		mdsEvent.ExecuteSuccess = isSuccessful;
		mdsEvent.IsPartial = isPartial;
		mdsEvent.ClientType = clientType;
		mdsEvent.ClientFunction = clientFunction;
		string text = GetMonitoringTag(isFanout, operation);
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1545954785) && !string.IsNullOrWhiteSpace(mdsEvent.FanoutConstellations))
		{
			text = mdsEvent.FanoutConstellations;
		}
		if (isSuccessful && !isPartial)
		{
			monitor.Success(text);
		}
		else
		{
			if (exception != null)
			{
				if (exception.InnerException != null)
				{
					mdsEvent.Error = exception.InnerException.GetType().FullName;
					mdsEvent.ErrorMessage = exception.InnerException.Message;
				}
				else
				{
					mdsEvent.Error = exception.GetType().FullName;
					mdsEvent.ErrorMessage = exception.Message;
				}
			}
			monitor.UnexpectedFailure(text);
		}
		((EventEmitter<MarsLookupServiceEvent>)(object)mdsLog).EmitEvent(mdsEvent);
		ULS.SendTraceTag(19215384u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("CRID={0} ,N={1}, TID={2}, OT={3}, ES={4}, DL={5}, IP={6}, CST={7}, FC={8}, FCC={9}, MT={10}, CT={11}, CF={12}, E={13}, EM={14}", new object[15]
		{
			mdsEvent.CorrelationId, mdsEvent.Node, mdsEvent.TenantId, mdsEvent.OperationType, mdsEvent.ExecuteSuccess, mdsEvent.DispatchLatency, mdsEvent.IsPartial, mdsEvent.Constellation, mdsEvent.FanoutConstellations, mdsEvent.FanoutConstellationsCount,
			text, mdsEvent.ClientType, mdsEvent.ClientFunction, mdsEvent.Error, mdsEvent.ErrorMessage
		}));
	}

	private string GetMonitoringTag(bool isFanout, string operationType)
	{
		return string.Format("{0}-{1}", isFanout ? "MultiLevelFanout" : "Standard", operationType);
	}

	private GraphQueryResult DoGraphQuery(byte[] queryTree, long? inputGenerationId, Guid tenantId, Guid correlationId, string indexSystemName, long userId, string routingId, TimeSpan timeout, List<long> validActorIds, IDictionary<string, object> extendedPropertyBag, bool wrapEvaluationExceptions, bool topLevel, string indexComponent)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		QuerySystemState querySystemState = this.querySystemState;
		IIndexCellSelector indexCellSelector = querySystemState.GetIndexCellSelector(indexSystemName, indexComponent);
		if (wrapEvaluationExceptions)
		{
			indexCellSelector = new SelectorFailureHandler(indexCellSelector);
		}
		RequestLoadMap requestLoadMap = querySystemState.GetRequestLoadMap(indexSystemName);
		long num;
		if (inputGenerationId.HasValue)
		{
			num = inputGenerationId.Value;
		}
		else
		{
			GenerationId last = GenerationId.Last;
			num = ((GenerationId)(ref last)).AsInt64();
		}
		long generationId = num;
		GraphQueryParameters parameters = new GraphQueryParameters(queryTree, generationId, tenantId, correlationId, userId, routingId, validActorIds, extendedPropertyBag);
		GraphQueryLookup lookup = new GraphQueryLookup(parameters, indexCellSelector, queryExecutor, EnableCompression, requestLoadMap);
		return PerformLookup<InternalResult<GraphQueryResult>, GraphQueryResult>(lookup, "Graph query lookup", queryRetries, timeout, null, topLevel);
	}

	private GraphQueryResult ExecuteMultiLevelDispatchGraphQuery(byte[] queryTree, long? inputGenerationId, Guid tenantId, Guid correlationId, string indexSystemName, long userId, string routingId, TimeSpan timeout, List<long> validActorIds, IDictionary<string, object> extendedPropertyBag, IList<ConstellationInfo> targets)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		long num;
		if (inputGenerationId.HasValue)
		{
			num = inputGenerationId.Value;
		}
		else
		{
			GenerationId last = GenerationId.Last;
			num = ((GenerationId)(ref last)).AsInt64();
		}
		long num2 = num;
		ExecuteIndexSystemGraphQueryParameters val = new ExecuteIndexSystemGraphQueryParameters(num2, tenantId, correlationId, userId, routingId, validActorIds, extendedPropertyBag);
		if (EnableCompression)
		{
			((AbstractQueryParameters)val).Query = queryTree;
		}
		else
		{
			((AbstractQueryParameters)val).SerializedQuery = queryTree;
		}
		return indexSystemsQueryExecutor.ExecuteGraphQuery(val, targets, new EventTimer(), timeout);
	}

	public QueryResult DescribeResults(byte[] query, Guid tenantId, Guid partitionKey, Guid correlationId, string routingId, IList<long> docIds, IList<FieldSpec> fields, long? inputGenerationId, string indexSystemName, TimeSpan timeout)
	{
		return DescribeResultsWithPropertyBag(query, tenantId, partitionKey, correlationId, routingId, docIds, fields, inputGenerationId, indexSystemName, timeout, null);
	}

	public QueryResult DescribeResultsWithPropertyBag(byte[] query, Guid tenantId, Guid partitionKey, Guid correlationId, string routingId, IList<long> docIds, IList<FieldSpec> fields, long? inputGenerationId, string indexSystemName, TimeSpan timeout, IDictionary<string, object> extendedPropertyBag)
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		bool isFanout = false;
		if (TryMultiLevelDispatchRequest(tenantId, partitionKey, "DescribeResults", graphRequest: false, (IList<ConstellationInfo> x) => ExecuteMultiLevelDescribeResults(query, tenantId, correlationId, routingId, docIds, fields, inputGenerationId, indexSystemName, timeout, extendedPropertyBag, x), out var result, out isFanout))
		{
			return result;
		}
		QuerySystemState querySystemState = this.querySystemState;
		IIndexCellSelector indexCellSelector = querySystemState.GetIndexCellSelector(indexSystemName, null);
		RequestLoadMap requestLoadMap = querySystemState.GetRequestLoadMap(indexSystemName);
		bool rankLogRequested;
		IList<FieldSpec> list = ExtractDocSumFields(fields, out rankLogRequested);
		AddPhysicalFieldNames(list, indexSystemName, querySystemState.SchemaCatalog);
		if (rankLogRequested)
		{
			ULS.SendTraceTag(2401172u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("{0} field requested from DescribeResults. This field can only be retrived from MarsLookupOperator.The {0} field will not be retrieved.", new object[1] { MarsLookupUtils.RankDetailFieldName }));
		}
		long num;
		if (inputGenerationId.HasValue)
		{
			num = inputGenerationId.Value;
		}
		else
		{
			GenerationId armageddon = GenerationId.Armageddon;
			num = ((GenerationId)(ref armageddon)).AsInt64();
		}
		long generationId = num;
		return DoDescribeResults(query, tenantId, correlationId, routingId, docIds, generationId, indexCellSelector, list, timeout, querySystemState, requestLoadMap, extendedPropertyBag, topLevel: true);
	}

	private QueryResult DoDescribeResults(byte[] query, Guid tenantId, Guid correlationId, string routingId, IList<long> docIds, long generationId, IIndexCellSelector selector, IList<FieldSpec> docSumfieldSpecs, TimeSpan timeout, QuerySystemState lookupSelectors, RequestLoadMap loadMap, IDictionary<string, object> extendedPropertyBag, bool topLevel)
	{
		EventTimer eventTimer = new EventTimer(applicationId, nodeName, correlationId, EventTimer.Type.DocSum, lookupSelectors.GetUlsHandle(selector.IndexSystem.Name));
		eventTimer.Start();
		DocSumLookup lookup = new DocSumLookup(selector, queryExecutor, docIds, docSumfieldSpecs, generationId, tenantId, correlationId, routingId, query, EnableCompression && query.Length > MinimumQueryCompressionSize, loadMap, extendedPropertyBag);
		return PerformLookup<InternalResult<QueryResult>, QueryResult>(lookup, "DocSum lookup", queryRetries, timeout, eventTimer, topLevel);
	}

	private QueryResult ExecuteMultiLevelDescribeResults(byte[] query, Guid tenantId, Guid correlationId, string routingId, IList<long> docIds, IList<FieldSpec> fields, long? inputGenerationId, string indexSystemName, TimeSpan timeout, IDictionary<string, object> extendedPropertyBag, IList<ConstellationInfo> targets)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		bool rankLogRequested;
		IList<FieldSpec> requestFields = ExtractDocSumFields(fields, out rankLogRequested);
		AddPhysicalFieldNames(requestFields, indexSystemName, querySystemState.SchemaCatalog);
		if (rankLogRequested)
		{
			ULS.SendTraceTag(9196363u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("{0} field requested from DescribeResults. This field can only be retrived from MarsLookupOperator.The {0} field will not be retrieved.", new object[1] { MarsLookupUtils.RankDetailFieldName }));
		}
		long num;
		if (inputGenerationId.HasValue)
		{
			num = inputGenerationId.Value;
		}
		else
		{
			GenerationId last = GenerationId.Last;
			num = ((GenerationId)(ref last)).AsInt64();
		}
		long num2 = num;
		ExecuteIndexSystemDescribeResultsParameters val = new ExecuteIndexSystemDescribeResultsParameters();
		DescribeResultsParameters val2 = new DescribeResultsParameters();
		((AbstractQueryParameters)val2).CorrelationId = correlationId;
		val2.DocSumCollapseValueList = null;
		val2.DocumentIds = docIds;
		((AbstractQueryParameters)val2).Query = query;
		((AbstractQueryParameters)val2).QueryGeneration = GenerationId.op_Implicit(num2);
		((AbstractQueryParameters)val2).RequestFields = fields;
		((AbstractQueryParameters)val2).TenantId = tenantId;
		((AbstractQueryParameters)val2).Timeout = timeout;
		((AbstractQueryParameters)val2).SerializedQuery = null;
		((AbstractQueryParameters)val2).ExtendedPropertyBag = extendedPropertyBag;
		val.Parameters = val2;
		val.RoutingId = routingId;
		ExecuteIndexSystemDescribeResultsParameters val3 = val;
		if (EnableCompression)
		{
			((AbstractQueryParameters)val3.Parameters).Query = query;
		}
		else
		{
			((AbstractQueryParameters)val3.Parameters).SerializedQuery = query;
		}
		IndexSystemDocSumResult val4 = indexSystemsQueryExecutor.DescribeResults(val3, targets, new EventTimer(), timeout, allowPartialResults: false);
		return QueryExecutor.BuildDocSumResult(val3.Parameters, val4.DocSums);
	}

	public IList<byte[]> GetTermStatistics(byte[] query, Guid tenantId, Guid partitionKey, Guid correlationId, bool queryAllFragments, long? queryGeneration, string rankModelId, string indexSystemName, TimeSpan timeout)
	{
		return GetTermStatisticsWithPropertyBag(query, tenantId, partitionKey, correlationId, queryAllFragments, queryGeneration, rankModelId, indexSystemName, timeout, null);
	}

	public IList<byte[]> GetTermStatisticsWithPropertyBag(byte[] query, Guid tenantId, Guid partitionKey, Guid correlationId, bool queryAllFragments, long? queryGeneration, string rankModelId, string indexSystemName, TimeSpan timeout, IDictionary<string, object> extendedPropertyBag)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		bool isFanout = false;
		if (TryMultiLevelDispatchRequest(tenantId, partitionKey, "GetTermStatistics", graphRequest: false, (IList<ConstellationInfo> x) => ExecuteMultiLevelDispatchGetTermStatistics(query, tenantId, correlationId, queryAllFragments, queryGeneration, rankModelId, timeout, extendedPropertyBag, x), out var result, out isFanout))
		{
			return result;
		}
		long num;
		if (queryGeneration.HasValue)
		{
			num = queryGeneration.Value;
		}
		else
		{
			GenerationId armageddon = GenerationId.Armageddon;
			num = ((GenerationId)(ref armageddon)).AsInt64() - 1;
		}
		long num2 = num;
		RequestLoadMap requestLoadMap = querySystemState.GetRequestLoadMap(indexSystemName);
		TermStatisticsParameters val = new TermStatisticsParameters();
		((AbstractQueryParameters)val).TenantId = tenantId;
		((AbstractQueryParameters)val).CorrelationId = correlationId;
		val.QueryAllFragments = queryAllFragments;
		((AbstractQueryParameters)val).QueryGeneration = GenerationId.op_Implicit(num2);
		val.RankingModelId = rankModelId;
		((AbstractQueryParameters)val).ExtendedPropertyBag = extendedPropertyBag;
		TermStatisticsParameters val2 = val;
		if (EnableCompression)
		{
			((AbstractQueryParameters)val2).Query = query;
		}
		else
		{
			((AbstractQueryParameters)val2).SerializedQuery = query;
		}
		TermStatisticsLookup lookup = new TermStatisticsLookup(val2, querySystemState.GetIndexCellSelector(indexSystemName, null), queryExecutor, requestLoadMap);
		return PerformLookup<InternalResult<IList<byte[]>>, IList<byte[]>>(lookup, "Term Statistics", queryRetries, timeout, new EventTimer(), topLevel: true);
	}

	private IList<byte[]> ExecuteMultiLevelDispatchGetTermStatistics(byte[] query, Guid tenantId, Guid correlationId, bool queryAllFragments, long? queryGeneration, string rankModelId, TimeSpan timeout, IDictionary<string, object> extendedPropertyBag, IList<ConstellationInfo> targets)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		long num;
		if (queryGeneration.HasValue)
		{
			num = queryGeneration.Value;
		}
		else
		{
			GenerationId armageddon = GenerationId.Armageddon;
			num = ((GenerationId)(ref armageddon)).AsInt64() - 1;
		}
		long num2 = num;
		TermStatisticsParameters val = new TermStatisticsParameters();
		((AbstractQueryParameters)val).TenantId = tenantId;
		((AbstractQueryParameters)val).CorrelationId = correlationId;
		val.QueryAllFragments = queryAllFragments;
		((AbstractQueryParameters)val).QueryGeneration = GenerationId.op_Implicit(num2);
		val.RankingModelId = rankModelId;
		((AbstractQueryParameters)val).ExtendedPropertyBag = extendedPropertyBag;
		TermStatisticsParameters val2 = val;
		if (EnableCompression)
		{
			((AbstractQueryParameters)val2).Query = query;
		}
		else
		{
			((AbstractQueryParameters)val2).SerializedQuery = query;
		}
		IList<byte[]> isResult = indexSystemsQueryExecutor.ExecuteGetTermStatistics(val2, targets, new EventTimer(), timeout);
		return QueryExecutor.BuildTermStatisticsResult(isResult);
	}

	public TermFrequencies ReadTermFrequencies(Guid tenantId, string fullTextIndex, long minFrequency, string start, int maxResults, bool occs, string indexSystemName, TimeSpan timeout)
	{
		return ReadTermFrequenciesWithPropertyBag(tenantId, fullTextIndex, minFrequency, start, maxResults, occs, indexSystemName, timeout, null);
	}

	public TermFrequencies ReadTermFrequenciesWithPropertyBag(Guid tenantId, string fullTextIndex, long minFrequency, string start, int maxResults, bool occs, string indexSystemName, TimeSpan timeout, IDictionary<string, object> extendedPropertyBag)
	{
		return ExecuteTermFrequencyLookup(new TermFrequencyParameters(indexSystemName, tenantId, fullTextIndex, occs, minFrequency, start, maxResults, extendedPropertyBag), timeout);
	}

	public TermFrequencies GetTermFrequencies(Guid tenantId, string fullTextIndex, IList<string> terms, bool occs, string indexSystemName, TimeSpan timeout)
	{
		return GetTermFrequenciesWithPropertyBag(tenantId, fullTextIndex, terms, occs, indexSystemName, timeout, null);
	}

	public TermFrequencies GetTermFrequenciesWithPropertyBag(Guid tenantId, string fullTextIndex, IList<string> terms, bool occs, string indexSystemName, TimeSpan timeout, IDictionary<string, object> extendedPropertyBag)
	{
		return ExecuteTermFrequencyLookup(new TermFrequencyParameters(indexSystemName, tenantId, fullTextIndex, occs, terms, 0L, null, 0, extendedPropertyBag), timeout);
	}

	public Guid GetApplicationId()
	{
		return applicationId;
	}

	private TermFrequencies ExecuteTermFrequencyLookup(TermFrequencyParameters termFrequencyParameters, TimeSpan timeout)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		bool isFanout = false;
		Guid tenantId = termFrequencyParameters.TenantId;
		Guid empty = Guid.Empty;
		Func<IList<ConstellationInfo>, TermFrequencies> executeMultiLevelDispatchRequest = (IList<ConstellationInfo> x) => ExecuteMultiLevelDispatchTermFrequencyLookup(termFrequencyParameters, timeout, x);
		SupportedProducts? productName = EnvironmentUtils.GetProductName();
		if (TryMultiLevelDispatchRequest(tenantId, empty, "TermFrequencyLookup", graphRequest: false, executeMultiLevelDispatchRequest, out var result, out isFanout, (int)productName.GetValueOrDefault() == 0 && productName.HasValue))
		{
			return result;
		}
		QuerySystemState querySystemState = this.querySystemState;
		IIndexCellSelector indexCellSelector = querySystemState.GetIndexCellSelector(termFrequencyParameters.IndexSystemName, null);
		RequestLoadMap requestLoadMap = querySystemState.GetRequestLoadMap(termFrequencyParameters.IndexSystemName);
		TermFrequencyLookup lookup = new TermFrequencyLookup(termFrequencyParameters, indexCellSelector, queryExecutor, requestLoadMap);
		EventTimer timer = new EventTimer(applicationId, nodeName, Guid.Empty, EventTimer.Type.Query, querySystemState.GetUlsHandle(termFrequencyParameters.IndexSystemName));
		return PerformLookup<InternalResult<TermFrequencies>, TermFrequencies>(lookup, "Term frequency lookup", queryRetries, timeout, timer, topLevel: true);
	}

	private TermFrequencies ExecuteMultiLevelDispatchTermFrequencyLookup(TermFrequencyParameters termFrequencyParameters, TimeSpan timeout, IList<ConstellationInfo> targets)
	{
		EventTimer timer = new EventTimer(applicationId, nodeName, Guid.Empty, EventTimer.Type.Query, dispatchUlsHandle);
		DictionaryFrequencyParameters parameters = TermFrequencyLookup.CreateDictionaryFrequencyParameters(termFrequencyParameters, timeout);
		DictionaryFrequencyResult dictionaryFrequencyResult = indexSystemsQueryExecutor.ExecuteTermFrequencyLookup(parameters, targets, timer, timeout);
		return QueryExecutor.BuildTermFrequenciesResult(dictionaryFrequencyResult);
	}

	private static TRes PerformLookup<TInternal, TRes>(ILookup<TInternal> lookup, string description, int maxRetries, TimeSpan timeout, EventTimer timer, bool topLevel) where TInternal : InternalResult<TRes>
	{
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		int num = maxRetries + 1;
		int i;
		for (i = 1; i <= num; i++)
		{
			if (!(timeout > TimeSpan.Zero))
			{
				break;
			}
			DateTime utcNow = DateTime.UtcNow;
			TInternal val = lookup.Run(timeout, timer);
			if (val.QueryFailed)
			{
				if (val.PermanentFailure)
				{
					if (topLevel)
					{
						throw new EvaluationException(description + " failed on " + i + " attempts due to permanent error. [" + val.FailMessage + "] Remaining time is: " + timeout.TotalSeconds + " seconds. Giving up.");
					}
					throw val.Failure;
				}
				ULS.SendTraceTag(2401173u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format(description + " failed on attempt " + i + "/" + num + ".", new object[0]));
				TimeSpan timeSpan = DateTime.UtcNow - utcNow;
				timeout -= ((timeSpan > timeout) ? timeout : timeSpan);
				continue;
			}
			return val.Result;
		}
		throw new EvaluationException(description + " failed on " + i + " attempts. Remaining time is: " + timeout.TotalSeconds + " seconds. Giving up.");
	}

	private static IList<FieldSpec> ExtractDocSumFields(IEnumerable<FieldSpec> requestFields, out bool rankLogRequested)
	{
		if (requestFields == null)
		{
			rankLogRequested = false;
			return null;
		}
		IEnumerable<FieldSpec> source = requestFields.Where((FieldSpec field) => !MarsLookupUtils.IsRankDetail(field));
		rankLogRequested = requestFields.Count() != source.Count();
		return source.ToList();
	}

	private static void RepairFieldResults(IList<FieldSpec> requestFields, QueryResult result)
	{
		IList<IFieldResultsReader> fieldResults = result.FieldResults;
		IFieldResultsReader val = fieldResults[fieldResults.Count - 1];
		IFieldResultsReader[] array = (IFieldResultsReader[])(object)new IFieldResultsReader[requestFields.Count];
		int num = 0;
		for (int i = 0; i < requestFields.Count; i++)
		{
			if (MarsLookupUtils.IsRankDetail(requestFields[i]))
			{
				array[i] = val;
				num++;
			}
			else
			{
				array[i] = fieldResults[i - num];
			}
		}
		result.FieldResults = array;
	}

	private static void AddPhysicalFieldNames(IEnumerable<FieldSpec> requestFields, string indexSystemName, ISchemaCatalog schema)
	{
		if (requestFields == null)
		{
			return;
		}
		foreach (FieldSpec requestField in requestFields)
		{
			if (requestField.PhysicalName == null)
			{
				requestField.PhysicalName = schema.GetFieldName(indexSystemName, requestField.Pid);
			}
		}
	}

	public IndexSystemQueryResult ExecuteIndexSystemQuery(ExecuteQueryRequest<ExecuteQueryParameters> request)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		QuerySystemState querySystemState = this.querySystemState;
		string defaultFastServerIndexSystem = querySystemState.GetDefaultFastServerIndexSystem();
		EventTimer eventTimer = new EventTimer(applicationId, nodeName, ((AbstractQueryRequest)request).CorrelationId, EventTimer.Type.Query, querySystemState.GetUlsHandle(defaultFastServerIndexSystem));
		eventTimer.Start();
		IIndexCellSelector cellSelector = new SelectorFailureHandler(querySystemState.GetIndexCellSelector(defaultFastServerIndexSystem, null));
		RequestLoadMap requestLoadMap = querySystemState.GetRequestLoadMap(defaultFastServerIndexSystem);
		GenerationId queryGeneration = ((AbstractQueryParameters)request.Parameters).QueryGeneration;
		long generationId = ((GenerationId)(ref queryGeneration)).AsInt64();
		bool rankLogRequested = false;
		bool flag = Flighting.IsFeatureEnabled("MultiLevelDispatchOptimizedDocsumRetrievalServerSide");
		IList<FieldSpec> docSumFields = ((request.Parameters.ForceEarlyDocSumsRetrieval || !flag) ? ExtractDocSumFields(((AbstractQueryParameters)request.Parameters).RequestFields, out rankLogRequested) : null);
		bool allowPartialResults = false;
		string routingId;
		IList<string> refinerSpecs;
		if (((AbstractQueryParameters)request.Parameters).ExtendedPropertyBag != null)
		{
			if (!((AbstractQueryParameters)request.Parameters).ExtendedPropertyBag.TryGetValue("routingId", out var value) || (routingId = value as string) == null)
			{
				routingId = Guid.NewGuid().ToString();
			}
			if (!((AbstractQueryParameters)request.Parameters).ExtendedPropertyBag.TryGetValue("refinerSpec", out value) || (refinerSpecs = value as IList<string>) == null)
			{
				refinerSpecs = new List<string>();
			}
			if (((AbstractQueryParameters)request.Parameters).ExtendedPropertyBag.TryGetValue("retrieveRankLog", out value) && value is bool)
			{
				rankLogRequested = (bool)value;
			}
			if (((AbstractQueryParameters)request.Parameters).ExtendedPropertyBag.TryGetValue("AllowPartialResults", out value) && value is bool)
			{
				allowPartialResults = (bool)value;
			}
		}
		else
		{
			routingId = Guid.NewGuid().ToString();
			refinerSpecs = new List<string>();
		}
		MarsQueryParameters parameters = new MarsQueryParameters(((AbstractQueryParameters)request.Parameters).Query, generationId, routingId, (int)request.Parameters.TrimHits, (int)request.Parameters.TrimOffset, request.Parameters.RankingModelId, rankLogRequested, docSumFields, request.Parameters.SortSpecification, refinerSpecs, ((AbstractQueryParameters)request.Parameters).TenantId, ((AbstractQueryRequest)request).CorrelationId, request.Parameters.CollapseSpecification, (int)request.Parameters.TotalRowsExactMinimum, request.Parameters.IndexScope, allowPartialResults, (QueryHints)0, ((AbstractQueryParameters)request.Parameters).ExtendedPropertyBag);
		using RefinerManager refinerHandler = new RefinerManager(tangoManager);
		IndexSystemQueryLookup lookup = new IndexSystemQueryLookup(parameters, refinerHandler, cellSelector, queryExecutor, EnableCompression && ((AbstractQueryParameters)request.Parameters).Query.Length > MinimumQueryCompressionSize, requestLoadMap);
		IndexSystemQueryResult result = PerformLookup<InternalResult<IndexSystemQueryResult>, IndexSystemQueryResult>(lookup, "Query lookup", queryRetries, ((AbstractQueryParameters)request.Parameters).Timeout, eventTimer, topLevel: false);
		eventTimer.Stop();
		return result;
	}

	public DictionaryFrequencyResult ExecuteIndexSystemDictionaryFrequency(DictionaryFrequencyRequest request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		QuerySystemState querySystemState = this.querySystemState;
		string defaultFastServerIndexSystem = querySystemState.GetDefaultFastServerIndexSystem();
		IIndexCellSelector cellSelector = new SelectorFailureHandler(querySystemState.GetIndexCellSelector(defaultFastServerIndexSystem, null));
		RequestLoadMap requestLoadMap = querySystemState.GetRequestLoadMap(defaultFastServerIndexSystem);
		DictionaryFrequencyLookup lookup = new DictionaryFrequencyLookup(request.Parameters, cellSelector, queryExecutor, requestLoadMap);
		EventTimer eventTimer = new EventTimer(applicationId, nodeName, Guid.Empty, EventTimer.Type.Query, querySystemState.GetUlsHandle(defaultFastServerIndexSystem));
		DictionaryFrequencyResult result = PerformLookup<InternalResult<DictionaryFrequencyResult>, DictionaryFrequencyResult>(lookup, "Term frequency lookup", queryRetries, request.Parameters.Timeout, eventTimer, topLevel: false);
		eventTimer.Stop();
		return result;
	}

	public IndexSystemTermStatisticsResult ExecuteIndexSystemTermStatistics(TermStatisticsRequest request)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		QuerySystemState querySystemState = this.querySystemState;
		string defaultFastServerIndexSystem = querySystemState.GetDefaultFastServerIndexSystem();
		IIndexCellSelector selector = new SelectorFailureHandler(querySystemState.GetIndexCellSelector(defaultFastServerIndexSystem, null));
		RequestLoadMap requestLoadMap = querySystemState.GetRequestLoadMap(defaultFastServerIndexSystem);
		TermStatisticsLookup lookup = new TermStatisticsLookup(request.Parameters, selector, queryExecutor, requestLoadMap);
		IList<byte[]> list = PerformLookup<InternalResult<IList<byte[]>>, IList<byte[]>>(lookup, "Term Statistics", queryRetries, ((AbstractQueryParameters)request.Parameters).Timeout, new EventTimer(), topLevel: false);
		return new IndexSystemTermStatisticsResult(list);
	}

	public ExecuteGraphQueryResult ExecuteIndexSystemGraphQuery(ExecuteQueryRequest<ExecuteIndexSystemGraphQueryParameters> request)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		IQuery val = Packer.UnpackQuery(((AbstractQueryParameters)request.Parameters).Query);
		QuerySystemState querySystemState = this.querySystemState;
		string defaultGraphServerIndexSystem = querySystemState.GetDefaultGraphServerIndexSystem();
		byte[] query = ((AbstractQueryParameters)request.Parameters).Query;
		GenerationId queryGeneration = ((AbstractQueryParameters)request.Parameters).QueryGeneration;
		GraphQueryResult val2 = DoGraphQuery(query, ((GenerationId)(ref queryGeneration)).AsInt64(), ((AbstractQueryParameters)request.Parameters).TenantId, ((AbstractQueryParameters)request.Parameters).CorrelationId, defaultGraphServerIndexSystem, ((ExecuteGraphQueryParameters)request.Parameters).UserId, request.Parameters.RoutingId, ((AbstractQueryParameters)request.Parameters).Timeout, request.Parameters.ValidActorIds, ((AbstractQueryParameters)request.Parameters).ExtendedPropertyBag, wrapEvaluationExceptions: true, topLevel: false, null);
		ExecuteGraphQueryResult val3 = new ExecuteGraphQueryResult((IIndexNodeQueryRequest)(object)request);
		Guid correlationId = ((AbstractQueryParameters)request.Parameters).CorrelationId;
		long actorId = val.ActorId;
		int num = (int)val2.NumResults;
		GenerationId queryGeneration2 = ((AbstractQueryParameters)request.Parameters).QueryGeneration;
		long num2 = ((GenerationId)(ref queryGeneration2)).AsInt64();
		GenerationId queryGeneration3 = ((AbstractQueryParameters)request.Parameters).QueryGeneration;
		val3.SerializedQueryResult = Packer.Pack((ICheetahMessage)(object)GraphQueryModelMessageFactory.CreateGraphResult(correlationId, actorId, num, num2, ((GenerationId)(ref queryGeneration3)).AsInt64(), Enumerable.ToBytes<Edge>((IEnumerable<Edge>)val2.Edges)));
		return val3;
	}

	public IndexSystemDocSumResult ExecuteIndexSystemDescribeResults(ExecuteQueryRequest<ExecuteIndexSystemDescribeResultsParameters> request)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		QuerySystemState querySystemState = this.querySystemState;
		string defaultFastServerIndexSystem = querySystemState.GetDefaultFastServerIndexSystem();
		IIndexCellSelector indexCellSelector = new SelectorFailureHandler(querySystemState.GetIndexCellSelector(defaultFastServerIndexSystem, null));
		RequestLoadMap requestLoadMap = querySystemState.GetRequestLoadMap(defaultFastServerIndexSystem);
		bool rankLogRequested;
		IList<FieldSpec> list = ExtractDocSumFields(((AbstractQueryParameters)request.Parameters.Parameters).RequestFields, out rankLogRequested);
		AddPhysicalFieldNames(list, defaultFastServerIndexSystem, querySystemState.SchemaCatalog);
		if (rankLogRequested)
		{
			ULS.SendTraceTag(9196365u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("{0} field requested from DescribeResults. This field can only be retrived from MarsLookupOperator.The {0} field will not be retrieved.", new object[1] { MarsLookupUtils.RankDetailFieldName }));
		}
		GenerationId queryGeneration = ((AbstractQueryParameters)request.Parameters.Parameters).QueryGeneration;
		long num = ((GenerationId)(ref queryGeneration)).AsInt64();
		if (num <= 0)
		{
			GenerationId armageddon = GenerationId.Armageddon;
			num = ((GenerationId)(ref armageddon)).AsInt64();
		}
		EventTimer eventTimer = new EventTimer(applicationId, nodeName, ((AbstractQueryRequest)request).CorrelationId, EventTimer.Type.DocSum, querySystemState.GetUlsHandle(indexCellSelector.IndexSystem.Name));
		eventTimer.Start();
		IndexSystemDocSumLookup lookup = new IndexSystemDocSumLookup(indexCellSelector, queryExecutor, request.Parameters.Parameters.DocumentIds, list, num, ((AbstractQueryParameters)request.Parameters.Parameters).TenantId, ((AbstractQueryParameters)request.Parameters.Parameters).CorrelationId, request.Parameters.RoutingId, ((AbstractQueryParameters)request.Parameters.Parameters).Query, EnableCompression && ((AbstractQueryParameters)request.Parameters.Parameters).Query.Length > MinimumQueryCompressionSize, requestLoadMap, ((AbstractQueryParameters)request.Parameters.Parameters).ExtendedPropertyBag);
		return PerformLookup<InternalResult<IndexSystemDocSumResult>, IndexSystemDocSumResult>(lookup, "DocSum lookup", queryRetries, ((AbstractQueryParameters)request.Parameters.Parameters).Timeout, eventTimer, topLevel: false);
	}

	public IndexSystemQueryResult ExecuteIndexSystemWarmupQuery(ExecuteQueryRequest<ExecuteWarmupQueryParameters> request)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		QuerySystemState querySystemState = this.querySystemState;
		string defaultFastServerIndexSystem = querySystemState.GetDefaultFastServerIndexSystem();
		IIndexCellSelector indexCellSelector = new SelectorFailureHandler(querySystemState.GetIndexCellSelector(defaultFastServerIndexSystem, null));
		RequestLoadMap requestLoadMap = querySystemState.GetRequestLoadMap(defaultFastServerIndexSystem);
		GenerationId queryGeneration = ((AbstractQueryParameters)request.Parameters).QueryGeneration;
		long generationId = ((GenerationId)(ref queryGeneration)).AsInt64();
		WarmupQueryParameters parameters = new WarmupQueryParameters(((AbstractQueryParameters)request.Parameters).Query, generationId, string.Empty, ((AbstractQueryParameters)request.Parameters).TenantId, ((AbstractQueryParameters)request.Parameters).CorrelationId, request.Parameters.WarmupSpecification, request.Parameters.IndexScope, ((AbstractQueryParameters)request.Parameters).ExtendedPropertyBag);
		IndexSystemCacheWarmupLookup lookup = new IndexSystemCacheWarmupLookup(parameters, indexCellSelector, queryExecutor, EnableCompression, requestLoadMap);
		EventTimer eventTimer = new EventTimer(applicationId, nodeName, ((AbstractQueryParameters)request.Parameters).CorrelationId, EventTimer.Type.Query, querySystemState.GetUlsHandle(indexCellSelector.IndexSystem.Name));
		eventTimer.Start();
		return PerformLookup<InternalResult<IndexSystemQueryResult>, IndexSystemQueryResult>(lookup, "Cache warmup lookup", queryRetries, ((AbstractQueryParameters)request.Parameters).Timeout, eventTimer, topLevel: false);
	}

	internal bool TryMultiLevelDispatchRequest<T>(Guid tenantId, Guid partitionKey, string operation, bool graphRequest, Func<IList<ConstellationInfo>, T> executeMultiLevelDispatchRequest, out T result, out bool isFanout, bool forceFanout = false, MarsLookupServiceEvent mdsEvent = null)
	{
		isFanout = false;
		result = default(T);
		IList<ConstellationInfo> list = (forceFanout ? queryRoutingService.GetAllTargetEndpoints() : queryRoutingService.GetTargetEndpoints(tenantId, partitionKey, graphRequest));
		if (list != null && list.Any())
		{
			ULS.SendTraceTag(9196366u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, $"Executing multilevel dispatch for tenant {tenantId}, partition key {partitionKey}, operation {operation}");
			isFanout = true;
			if (mdsEvent != null)
			{
				string[] array = list.Select((ConstellationInfo target) => target.Name).ToArray();
				Array.Sort(array);
				mdsEvent.FanoutConstellations = string.Join(",", array);
				mdsEvent.FanoutConstellationsCount = list.Count;
			}
			result = executeMultiLevelDispatchRequest(list);
			return true;
		}
		if (mdsEvent != null)
		{
			mdsEvent.FanoutConstellations = queryExecutor.ConstellationName;
			mdsEvent.FanoutConstellationsCount = 1;
		}
		return false;
	}
}
