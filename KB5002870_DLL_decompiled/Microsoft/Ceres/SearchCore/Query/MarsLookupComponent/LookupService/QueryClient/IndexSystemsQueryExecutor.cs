using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.GraphQueryModel;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;
using no.fast.cheetah;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal class IndexSystemsQueryExecutor : IIndexSystemsQueryExecutor
{
	private sealed class EndpointChecker : IDisposable
	{
		private const int SleepTime = 30000;

		private readonly IndexNodeQueryServices queryServices;

		private readonly QueryDispatchRouter.IndexSystemCell cell;

		private readonly string endpoint;

		private readonly Guid checkGuid;

		private Timer checker;

		public EndpointChecker(IndexNodeQueryServices queryServices, QueryDispatchRouter.IndexSystemCell cell, string endpoint)
		{
			this.queryServices = queryServices;
			this.cell = cell;
			this.endpoint = endpoint;
			checkGuid = Guid.NewGuid();
		}

		public void Start()
		{
			checker = new Timer(CheckEndpoint);
			checker.Change(0, -1);
		}

		private void CheckEndpoint(object state)
		{
			try
			{
				ULS.SendTraceTag(17609802u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Checking endpoint {0}", new object[1] { endpoint });
				QueryServiceProxy service = queryServices.GetService(endpoint);
				service.QueryService.RequestAllStatuses(checkGuid);
				ULS.SendTraceTag(17609803u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Endpoint {0} found available", new object[1] { endpoint });
				cell.SetAvailable();
			}
			catch (Exception)
			{
				ULS.SendTraceTag(17609804u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Endpoint check of {0} failed, retrying", new object[1] { endpoint });
				if (checker != null)
				{
					checker.Change(30000, -1);
				}
			}
		}

		public void Dispose()
		{
			Dispose(userRequested: true);
		}

		private void Dispose(bool userRequested)
		{
			if (checker != null)
			{
				checker.Dispose();
				checker = null;
			}
		}
	}

	private class TargetedSelector : IIndexCellSelector
	{
		private readonly IIndexCellSelection selectedIndexSystems;

		private static readonly IndexSystem staticIndexSystem;

		public IndexSystem IndexSystem { get; private set; }

		public TargetedSelector(IIndexCellSelection selectedIndexSystems)
		{
			this.selectedIndexSystems = selectedIndexSystems;
			IndexSystem = staticIndexSystem;
		}

		public IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, RequestLoadMap loadMap)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			GenerationId genesis = GenerationId.Genesis;
			selectedGenerationId = ((GenerationId)(ref genesis)).AsInt64();
			return selectedIndexSystems;
		}

		public IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, RequestLoadMap loadMap, bool allowPartialResults, out bool isPartial)
		{
			isPartial = false;
			return Select(queryGenerationId, out selectedGenerationId, routingId, loadMap);
		}

		public IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, RequestLoadMap loadMap, params int[] fragments)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			GenerationId genesis = GenerationId.Genesis;
			selectedGenerationId = ((GenerationId)(ref genesis)).AsInt64();
			return selectedIndexSystems;
		}

		public IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, bool allowPartialResults, out bool isPartial, RequestLoadMap loadMap, params int[] fragments)
		{
			isPartial = false;
			return Select(queryGenerationId, out selectedGenerationId, routingId, loadMap, fragments);
		}

		static TargetedSelector()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			IndexSystemSingleNodeTopology val = new IndexSystemSingleNodeTopology();
			val.NodeName = "SingleNode";
			staticIndexSystem = new IndexSystem("GraphIndex", (ITopology)(object)val);
		}
	}

	private const string DocumentIdDocSumMergerKillswitchLabel = "DocumentIdDocSumMergerKillswitch";

	private const string PropagateTimeoutKillswitchLabel = "PropagateTimeoutKillswitch";

	private const int ExecuteQueryTaskPoolSize = 50;

	private const int ExecuteGraphQueryTaskPoolSize = 50;

	private const int ExecuteDescribeResultsTaskPoolSize = 50;

	private const int ExecuteWarmupQueryTaskPoolSize = 50;

	private const int MaxDocsumPrefetchingTrimHits = 200;

	private const string EndpointDelimiter = "##";

	private static readonly Guid DocumentIdDocSumMergerKillswitch = new Guid("8013B121-FDF7-4A13-8F4A-37591122CD9E");

	private static readonly Guid PropagateTimeoutKillswitch = new Guid("38987C04-111F-4861-9B36-F1DE0537C1E9");

	private static readonly Guid UseSerializedQueryInDescribeResults = new Guid("B9DE20D4-DF83-407F-88DA-C9B55A625EDD");

	private static readonly LogContext graphLogContext = new LogContext("[ GraphQueryExecutor ] ");

	private static readonly byte[] emptyGraphResult = Packer.Pack((ICheetahMessage)new GraphResult(Guid.Empty, 0L, 0, 0L, 0L, new byte[0]));

	private readonly string clientEndpoint;

	private readonly LogContext log = new LogContext(typeof(IndexSystemsQueryExecutor));

	private readonly QueryStatistics statistics = new QueryStatistics();

	private readonly QuerySessions querySessions;

	private readonly ResourcePool<ExecuteQueryTask<ExecuteQueryParameters, IndexSystemQueryResult>> executeQueryTasks = new ResourcePool<ExecuteQueryTask<ExecuteQueryParameters, IndexSystemQueryResult>>(50, () => new ExecuteQueryTask<ExecuteQueryParameters, IndexSystemQueryResult>(), delegate(ExecuteQueryTask<ExecuteQueryParameters, IndexSystemQueryResult> task)
	{
		task.Clear();
	}, delegate(ExecuteQueryTask<ExecuteQueryParameters, IndexSystemQueryResult> task)
	{
		task.Clear();
	});

	private readonly ResourcePool<ExecuteQueryTask<ExecuteIndexSystemGraphQueryParameters, ExecuteGraphQueryResult>> executeGraphQueryTasks = new ResourcePool<ExecuteQueryTask<ExecuteIndexSystemGraphQueryParameters, ExecuteGraphQueryResult>>(50, () => new ExecuteQueryTask<ExecuteIndexSystemGraphQueryParameters, ExecuteGraphQueryResult>(), delegate(ExecuteQueryTask<ExecuteIndexSystemGraphQueryParameters, ExecuteGraphQueryResult> task)
	{
		task.Clear();
	}, delegate(ExecuteQueryTask<ExecuteIndexSystemGraphQueryParameters, ExecuteGraphQueryResult> task)
	{
		task.Clear();
	});

	private readonly ResourcePool<ExecuteQueryTask<ExecuteIndexSystemDescribeResultsParameters, IndexSystemDocSumResult>> describeResultsTasks = new ResourcePool<ExecuteQueryTask<ExecuteIndexSystemDescribeResultsParameters, IndexSystemDocSumResult>>(50, () => new ExecuteQueryTask<ExecuteIndexSystemDescribeResultsParameters, IndexSystemDocSumResult>(), delegate(ExecuteQueryTask<ExecuteIndexSystemDescribeResultsParameters, IndexSystemDocSumResult> task)
	{
		task.Clear();
	}, delegate(ExecuteQueryTask<ExecuteIndexSystemDescribeResultsParameters, IndexSystemDocSumResult> task)
	{
		task.Clear();
	});

	private readonly ResourcePool<ExecuteQueryTask<ExecuteWarmupQueryParameters, IndexSystemQueryResult>> executeWarmupQueryTasks = new ResourcePool<ExecuteQueryTask<ExecuteWarmupQueryParameters, IndexSystemQueryResult>>(50, () => new ExecuteQueryTask<ExecuteWarmupQueryParameters, IndexSystemQueryResult>(), delegate(ExecuteQueryTask<ExecuteWarmupQueryParameters, IndexSystemQueryResult> task)
	{
		task.Clear();
	}, delegate(ExecuteQueryTask<ExecuteWarmupQueryParameters, IndexSystemQueryResult> task)
	{
		task.Clear();
	});

	private readonly QueryRequestDispatcher dispatcher;

	private readonly Guid clientId;

	private readonly IndexNodeQueryServices queryServices;

	private readonly IndexNodeQueryClient queryClient;

	private readonly RequestLoadMap loadMap;

	private readonly IQueryDispatchRouter router;

	private readonly LogContext logContext = new LogContext("[ IndexSystemGraphQueryExecutor ] ");

	public IndexNodeQueryServices QueryServices => queryServices;

	public IIndexNodeQueryClient Client => (IIndexNodeQueryClient)(object)queryClient;

	internal IndexSystemsQueryExecutor(MarsLookupComponent component, IndexNodeQueryServices.ResetStatesForNode nodeResetter, IQueryDispatchRouter router, IIndexNodeQueryServiceFactory queryServiceFactory, string clientEndpoint)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Expected O, but got Unknown
		clientId = Guid.NewGuid();
		querySessions = new QuerySessions(clientId);
		queryClient = new IndexNodeQueryClient(clientId, querySessions, component);
		queryServices = new IndexNodeQueryServices(querySessions, nodeResetter, queryServiceFactory);
		dispatcher = new QueryRequestDispatcher(queryServices, encodedNodeName: true);
		loadMap = new RequestLoadMap();
		this.router = router;
		this.clientEndpoint = clientEndpoint;
	}

	public IndexSystemQueryResult ExecuteQuery(ExecuteQueryParameters parameters, IList<ConstellationInfo> targets, EventTimer timer, TimeSpan timeout, bool allowParialResults, out ISecondPassDescription secondPhaseDescription)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		bool flag = false;
		QuerySession session = querySessions.CreateSession();
		session.LoadMap = loadMap;
		session.AllowPartialResults = allowParialResults;
		IndexSystemQueryResult val = null;
		try
		{
			statistics.ExecuteQueryInitiated(((AbstractQueryParameters)parameters).CorrelationId, ((AbstractQueryParameters)parameters).TenantId);
			parameters.IsDistributed = targets != null && targets.Count > 1;
			parameters.SortSpecification = (string.IsNullOrEmpty(parameters.SortSpecification) ? "-[rank] +[docid]" : parameters.SortSpecification);
			if (((AbstractQueryParameters)parameters).ExtendedPropertyBag == null)
			{
				((AbstractQueryParameters)parameters).ExtendedPropertyBag = new Dictionary<string, object>();
			}
			if (((AbstractQueryParameters)parameters).RequestFields == null)
			{
				((AbstractQueryParameters)parameters).RequestFields = new List<FieldSpec>();
			}
			if (!KillSwitch.IsActivated(PropagateTimeoutKillswitch, "2017-6-6", "PropagateTimeoutKillswitch"))
			{
				((AbstractQueryParameters)parameters).Timeout = timeout;
			}
			parameters.ForceEarlyDocSumsRetrieval = true;
			ExecuteQueryParameters cellParam = new ExecuteQueryParameters(parameters);
			parameters.CollapseOnDocumentId = true;
			if (cellParam.IsDistributed)
			{
				ExecuteQueryParameters obj = cellParam;
				obj.TrimHits += cellParam.TrimOffset;
				cellParam.TrimOffset = 0L;
				if (OptimizedDocsumRetrieval())
				{
					parameters.ForceEarlyDocSumsRetrieval = false;
					cellParam.ForceEarlyDocSumsRetrieval = false;
				}
			}
			session.SizeSkew = GetSizeSkewFactor(targets);
			IIndexCellSelection selectedIndexSystems = router.LookupIndexSystemSources(((AbstractQueryParameters)parameters).TenantId, targets, parameters.IndexScope, session.LoadMap);
			foreach (IIndexCell cell in selectedIndexSystems.Cells)
			{
				CreateExecuteQueryTask<ExecuteQueryParameters, IndexSystemQueryResult>(session, cellParam, "FSIndex", executeQueryTasks, (IQueryTask)null, cell);
			}
			Func<IIndexCell, IQueryTask, IQueryTask> backupTask = (IIndexCell c, IQueryTask t) => CreateExecuteQueryTask<ExecuteQueryParameters, IndexSystemQueryResult>(session, cellParam, "FSIndex", executeQueryTasks, t, c);
			session.Failover = (IQueryTask task) => RunFailover(task, backupTask, selectedIndexSystems, ((AbstractQueryParameters)cellParam).CorrelationId, session);
			session.HasFailover = (IQueryTask task) => HasFailover(task, selectedIndexSystems, session);
			session.TaskDispatchStarted();
			dispatcher.DispatchQuerySession(session, session.LoadMap);
			session.TaskDispatchCompleted();
			session.AwaitingTasksCompletion();
			if (session.AwaitCompletion(timeout))
			{
				session.TasksCompleted();
				session.ThrowExceptionsIfFailed();
				val = QueryExecutor.MergeQueryResult<IndexSystemQueryResult>(parameters, session, timer, (Func<IndexSystemQueryResult, IDictionary<string, object>>)GetPropertyBag, (Func<IndexSystemQueryResult, IResultSet>)GetResultSet, (Func<IndexSystemQueryResult, IEnumerable<byte[]>>)GetAggregationBlobs, (Func<IndexSystemQueryResult, IDocSums>)GetDocSums, out secondPhaseDescription);
				if (val != null && session.IsPartial)
				{
					((AbstractQueryResult)val).IsPartial = true;
				}
				return val;
			}
			ULS.SendTraceTag(8746210u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query {0} timed out, task status is: {1}, timeout is:  {2}.", new object[3]
			{
				((AbstractQueryParameters)cellParam).CorrelationId,
				GetTimeoutInformation(session),
				timeout
			}));
			throw new TimeoutException(string.Format(CultureInfo.InvariantCulture, "Query timeout: {0}, timeout is: {1}", new object[2] { session, timeout }));
		}
		catch (ThreadAbortException)
		{
			secondPhaseDescription = null;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			flag = true;
			throw Extensions.PreserveStackTrace(ex3);
		}
		finally
		{
			statistics.ExecuteQueryFinished(((AbstractQueryParameters)parameters).CorrelationId, ((AbstractQueryParameters)parameters).TenantId, ((AbstractQueryParameters)parameters).ExtendedPropertyBag, session);
			int num = 0;
			int num2 = 0;
			if (val != null && val.ResultSet != null)
			{
				num = val.ResultSet.NumResults;
				num2 = val.ResultSet.TotalIncludingDuplicates;
			}
			TransferExecuteQueryEventData(session, num, num2, val == null);
			querySessions.CleanupSession(session, !flag);
		}
		return null;
	}

	private bool OptimizedDocsumRetrieval()
	{
		return Flighting.IsFeatureEnabled("MultiLevelDispatchOptimizedDocsumRetrieval");
	}

	internal static long GetSizeSkewFactor(IList<ConstellationInfo> targets)
	{
		long result = 1L;
		if (targets != null && targets.Count > 1)
		{
			double num = double.MaxValue;
			double num2 = double.MinValue;
			foreach (ConstellationInfo target in targets)
			{
				num = Math.Min(target.RelativeSize, num);
				num2 = Math.Max(target.RelativeSize, num2);
			}
			result = Convert.ToInt64(Math.Ceiling(num2 / num));
		}
		return result;
	}

	private bool HasFailover(IQueryTask task, IIndexCellSelection selectedIndexSystems, QuerySession session)
	{
		return QueryExecutor.HasFailover(task, selectedIndexSystems, session.LoadMap, QueryServices);
	}

	private bool RunFailover(IQueryTask task, Func<IIndexCell, IQueryTask, IQueryTask> backupTask, IIndexCellSelection selectedIndexSystems, Guid correlationId, QuerySession session)
	{
		if (QueryExecutor.RunFailover(task, backupTask, selectedIndexSystems, correlationId, session.LoadMap, dispatcher))
		{
			TriggerEndpointCheck(task);
			return true;
		}
		return false;
	}

	private void TriggerEndpointCheck(IQueryTask task)
	{
		if ((task.FailCause is CommunicationException || task.FailCause is TimeoutException) && task.IndexCell is QueryDispatchRouter.IndexSystemCell indexSystemCell && indexSystemCell.SetFailed(task.FailCause))
		{
			string serviceEndpoint = GetServiceEndpoint(task.Request.IndexNodeName);
			ULS.SendTraceTag(17609801u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Endpoint {0} failed because of communication failure {1}, triggering endpoint check", new object[2]
			{
				serviceEndpoint,
				Logs.ExceptionInfo(task.FailCause)
			});
			EndpointChecker endpointChecker = new EndpointChecker(queryServices, indexSystemCell, serviceEndpoint);
			endpointChecker.Start();
		}
	}

	public DictionaryFrequencyResult ExecuteTermFrequencyLookup(DictionaryFrequencyParameters parameters, IList<ConstellationInfo> targets, EventTimer timer, TimeSpan timeout)
	{
		bool flag = false;
		QuerySession session = querySessions.CreateSession();
		session.ProcessingOperation = MarsLookupUtils.OperationType.TermFrequencyRetrieval;
		session.LoadMap = loadMap;
		try
		{
			statistics.TermFrequencyInitiated(Guid.Empty, parameters.TenantId);
			session.SizeSkew = GetSizeSkewFactor(targets);
			IIndexCellSelection selectedIndexSystems = router.LookupIndexSystemSources(parameters.TenantId, targets, parameters.IndexName, session.LoadMap);
			foreach (IIndexCell cell in selectedIndexSystems.Cells)
			{
				CreateDictionaryFrequencyLookupTask(session, parameters, cell, null);
			}
			Func<IIndexCell, IQueryTask, IQueryTask> backupTask = (IIndexCell cell, IQueryTask task) => CreateDictionaryFrequencyLookupTask(session, parameters, cell, task);
			session.Failover = (IQueryTask task) => RunFailover(task, backupTask, selectedIndexSystems, ULS.CorrelationGet(), session);
			session.HasFailover = (IQueryTask task) => HasFailover(task, selectedIndexSystems, session);
			dispatcher.DispatchQuerySession(session, session.LoadMap);
			if (session.AwaitCompletion(timeout))
			{
				session.ThrowExceptionsIfFailed();
				return QueryExecutor.MergeDictionaryFrequencyResult(session);
			}
			throw new TimeoutException(string.Format(CultureInfo.InvariantCulture, "Term frequency timeout: {0}, timeout is: {1}", new object[2] { session, timeout }));
		}
		catch (ThreadAbortException)
		{
			return null;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			flag = true;
			throw Extensions.PreserveStackTrace(ex3);
		}
		finally
		{
			statistics.TermFrequencyFinished(Guid.Empty, parameters.TenantId);
			querySessions.CleanupSession(session, !flag);
		}
	}

	public IList<byte[]> ExecuteGetTermStatistics(TermStatisticsParameters parameters, IList<ConstellationInfo> targets, EventTimer timer, TimeSpan timeout)
	{
		bool flag = false;
		QuerySession session = querySessions.CreateSession();
		session.ProcessingOperation = MarsLookupUtils.OperationType.TermStatisticsRetrieval;
		session.LoadMap = loadMap;
		try
		{
			session.SizeSkew = GetSizeSkewFactor(targets);
			IIndexCellSelection selectedIndexSystems = router.LookupIndexSystemSources(((AbstractQueryParameters)parameters).TenantId, targets, "FSIndex", session.LoadMap);
			foreach (IIndexCell cell in selectedIndexSystems.Cells)
			{
				CreateTermStatisticsLookupTask(session, parameters, cell, null);
			}
			Func<IIndexCell, IQueryTask, IQueryTask> backupTask = (IIndexCell cell, IQueryTask task) => CreateTermStatisticsLookupTask(session, parameters, cell, task);
			session.Failover = (IQueryTask task) => RunFailover(task, backupTask, selectedIndexSystems, ((AbstractQueryParameters)parameters).CorrelationId, session);
			session.HasFailover = (IQueryTask task) => HasFailover(task, selectedIndexSystems, session);
			dispatcher.DispatchQuerySession(session, session.LoadMap);
			if (session.AwaitCompletion(timeout))
			{
				session.ThrowExceptionsIfFailed();
				return QueryExecutor.MergeTermStatistics(session);
			}
			throw new TimeoutException(string.Format(CultureInfo.InvariantCulture, "Term statistics timeout: {0}, timeout is: {1}", new object[2] { session, timeout }));
		}
		catch (ThreadAbortException)
		{
			return null;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			flag = true;
			throw Extensions.PreserveStackTrace(ex3);
		}
		finally
		{
			querySessions.CleanupSession(session, !flag);
		}
	}

	public GraphQueryResult ExecuteGraphQuery(ExecuteIndexSystemGraphQueryParameters parameters, IList<ConstellationInfo> targets, EventTimer timer, TimeSpan timeout)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected O, but got Unknown
		bool flag = false;
		byte[] query = ((AbstractQueryParameters)parameters).Query;
		IQuery val = Packer.UnpackQuery(query);
		QuerySession session = querySessions.CreateSession();
		session.ProcessingOperation = MarsLookupUtils.OperationType.GraphQueryExecution;
		session.LoadMap = loadMap;
		ExecuteIndexSystemGraphQueryParameters graphQueryParameters = new ExecuteIndexSystemGraphQueryParameters(parameters);
		session.SizeSkew = GetSizeSkewFactor(targets);
		IIndexCellSelection selectedIndexSystems = router.LookupIndexSystemSources(((AbstractQueryParameters)parameters).TenantId, targets, "GraphIndex", session.LoadMap);
		try
		{
			statistics.ExecuteQueryInitiated(((AbstractQueryParameters)parameters).CorrelationId, ((AbstractQueryParameters)parameters).TenantId);
			GraphQueryVisitor<ExecuteIndexSystemGraphQueryParameters> graphQueryVisitor = new GraphQueryVisitor<ExecuteIndexSystemGraphQueryParameters>((QuerySession querysession, ExecuteGraphQueryParameters queryparameters, IIndexCell indexcell, IIndexCellSelection indexcellselection, string indexname, ResourcePool<ExecuteQueryTask<ExecuteIndexSystemGraphQueryParameters, ExecuteGraphQueryResult>> tasks, IQueryTask failoversourcetask) => CreateExecuteGraphQueryTask(querysession, queryparameters, indexcell, indexcellselection, indexname, failoversourcetask, parameters.RoutingId, parameters.ValidActorIds), session, new TargetedSelector(selectedIndexSystems), graphQueryParameters, val, executeGraphQueryTasks, parameters.ValidActorIds, loadMap, createActorQuery: false);
			val.Accept((IGraphQueryModelVisitor)(object)graphQueryVisitor);
			Func<IIndexCell, IQueryTask, IQueryTask> backupTask = delegate(IIndexCell failoverCell, IQueryTask failedTask)
			{
				ExecuteIndexSystemGraphQueryParameters requestParameters = ((ExecuteQueryTask<ExecuteIndexSystemGraphQueryParameters, ExecuteGraphQueryResult>)failedTask).RequestParameters;
				if (graphQueryVisitor.QueryTasksMap.TryGetValue(failedTask.QueryRequestId, out var value))
				{
					ExecuteQueryTask<ExecuteIndexSystemGraphQueryParameters, ExecuteGraphQueryResult> executeQueryTask = CreateExecuteGraphQueryTask(session, (ExecuteGraphQueryParameters)(object)requestParameters, failoverCell, selectedIndexSystems, "GraphIndex", failedTask, requestParameters.RoutingId, requestParameters.ValidActorIds);
					graphQueryVisitor.QueryTasks[value] = executeQueryTask;
					graphQueryVisitor.QueryTasksMap.Remove(failedTask.QueryRequestId);
					graphQueryVisitor.QueryTasksMap[executeQueryTask.QueryRequestId] = value;
					ULS.SendTraceTag(9196369u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, graphLogContext.Format("Query failover task created - failed request id - {0}, failed cell - {1}, failovers request id - {2}, failover cell - {3}, reason - {4}", new object[5]
					{
						failedTask.QueryRequestId,
						failedTask.IndexCell.Name,
						executeQueryTask.QueryRequestId,
						executeQueryTask.IndexCell.Name,
						failedTask.FailCause
					}));
					return executeQueryTask;
				}
				return (IQueryTask)null;
			};
			session.Failover = (IQueryTask task) => RunFailover(task, backupTask, selectedIndexSystems, ((AbstractQueryParameters)parameters).CorrelationId, session);
			session.HasFailover = (IQueryTask task) => HasFailover(task, selectedIndexSystems, session);
			dispatcher.DispatchQuerySession(session, session.LoadMap);
			foreach (IQueryTask item in session.AllTasks.Where((IQueryTask task) => task.SkipTask))
			{
				ExecuteGraphQueryResult val2 = new ExecuteGraphQueryResult(item.Request);
				val2.SerializedQueryResult = emptyGraphResult;
				item.Complete((IIndexNodeQueryResult)(object)val2);
			}
			if (session.AwaitCompletion(timeout))
			{
				session.ThrowExceptionsIfFailed();
				return QueryExecutor.MergeGraphQueryResult<ExecuteIndexSystemGraphQueryParameters>(graphQueryVisitor, val, logContext);
			}
			ULS.SendTraceTag(9196370u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Graph query {0} timed out, task status is: {1}, timeout is:  {2}.", new object[3]
			{
				((AbstractQueryParameters)parameters).CorrelationId,
				GetTimeoutInformation(session),
				timeout
			}));
			throw new TimeoutException(string.Format(CultureInfo.InvariantCulture, "Graph query timeout: {0}, timeout is: {1}", new object[2] { session, timeout }));
		}
		catch (ThreadAbortException)
		{
			return null;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			flag = true;
			throw Extensions.PreserveStackTrace(ex3);
		}
		finally
		{
			statistics.ExecuteQueryFinished(((AbstractQueryParameters)parameters).CorrelationId, ((AbstractQueryParameters)parameters).TenantId, ((AbstractQueryParameters)parameters).ExtendedPropertyBag, session);
			querySessions.CleanupSession(session, !flag);
		}
	}

	public IndexSystemDocSumResult DescribeResults(ExecuteIndexSystemDescribeResultsParameters parameters, IList<ConstellationInfo> targets, EventTimer timer, TimeSpan timeout, bool allowPartialResults)
	{
		bool flag = false;
		QuerySession session = querySessions.CreateSession();
		session.ProcessingOperation = MarsLookupUtils.OperationType.DocSumRetrieval;
		session.LoadMap = loadMap;
		try
		{
			statistics.DocSumInitiated(((AbstractQueryParameters)parameters.Parameters).CorrelationId, ((AbstractQueryParameters)parameters.Parameters).TenantId);
			session.SizeSkew = GetSizeSkewFactor(targets);
			session.AllowPartialResults = allowPartialResults;
			IIndexCellSelection selectedIndexSystems = router.LookupIndexSystemSources(((AbstractQueryParameters)parameters.Parameters).TenantId, targets, "FSIndex", session.LoadMap);
			foreach (IIndexCell cell in selectedIndexSystems.Cells)
			{
				CreateDescribeResultsTask(session, parameters, "FSIndex", null, cell);
			}
			Func<IIndexCell, IQueryTask, IQueryTask> backupTask = (IIndexCell cell, IQueryTask task) => CreateDescribeResultsTask(session, parameters, "FSIndex", task, cell);
			session.Failover = (IQueryTask task) => RunFailover(task, backupTask, selectedIndexSystems, ((AbstractQueryParameters)parameters).CorrelationId, session);
			session.HasFailover = (IQueryTask task) => HasFailover(task, selectedIndexSystems, session);
			session.TaskDispatchStarted();
			dispatcher.DispatchQuerySession(session, session.LoadMap);
			session.TaskDispatchCompleted();
			session.AwaitingTasksCompletion();
			if (session.AwaitCompletion(timeout))
			{
				session.TasksCompleted();
				session.ThrowExceptionsIfFailed();
				if (!KillSwitch.IsActivated(DocumentIdDocSumMergerKillswitch, "2017-06-02", "DocumentIdDocSumMergerKillswitch"))
				{
					DocumentIdDocSumMerger documentIdDocSumMerger = new DocumentIdDocSumMerger(((AbstractQueryParameters)parameters.Parameters).CorrelationId, parameters.Parameters.DocumentIds, ExtractDocSums(session), ExtractDocSumAggreationResults(session));
					return documentIdDocSumMerger.Merge();
				}
				HeapDocSumMerger heapDocSumMerger = new HeapDocSumMerger(((AbstractQueryParameters)parameters.Parameters).CorrelationId, ExtractDocSums(session), ExtractDocSumAggreationResults(session));
				return heapDocSumMerger.Merge();
			}
			ULS.SendTraceTag(9196371u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("DocSum {0} timed out, task status is: {1}, timeout is: {2}.", new object[3]
			{
				((AbstractQueryParameters)parameters).CorrelationId,
				GetTimeoutInformation(session),
				timeout
			}));
			throw new TimeoutException($"Query timeout: {session}, timeout is: {timeout}");
		}
		catch (ThreadAbortException)
		{
			return null;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			flag = true;
			throw Extensions.PreserveStackTrace(ex3);
		}
		finally
		{
			statistics.DocSumFinished(((AbstractQueryParameters)parameters.Parameters).CorrelationId, ((AbstractQueryParameters)parameters.Parameters).TenantId);
			querySessions.CleanupSession(session, !flag);
		}
	}

	public IndexSystemQueryResult ExecuteWarmupQuery(ExecuteWarmupQueryParameters parameters, IList<ConstellationInfo> targets, EventTimer timer, TimeSpan timeout)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		bool flag = false;
		QuerySession session = querySessions.CreateSession();
		session.ProcessingOperation = MarsLookupUtils.OperationType.CacheWarmup;
		session.LoadMap = loadMap;
		session.Failover = null;
		IndexSystemQueryResult val = null;
		try
		{
			ExecuteWarmupQueryParameters cellParam = new ExecuteWarmupQueryParameters(parameters);
			session.SizeSkew = GetSizeSkewFactor(targets);
			IIndexCellSelection selectedIndexSystems = router.LookupIndexSystemSources(((AbstractQueryParameters)parameters).TenantId, targets, "FSIndex", session.LoadMap);
			foreach (IIndexCell cell in selectedIndexSystems.Cells)
			{
				CreateExecuteQueryTask<ExecuteWarmupQueryParameters, IndexSystemQueryResult>(session, cellParam, "FSIndex", executeWarmupQueryTasks, (IQueryTask)null, cell);
			}
			Func<IIndexCell, IQueryTask, IQueryTask> backupTask = (IIndexCell cell, IQueryTask task) => CreateExecuteQueryTask<ExecuteWarmupQueryParameters, IndexSystemQueryResult>(session, cellParam, "FSIndex", executeWarmupQueryTasks, task, cell);
			session.Failover = (IQueryTask task) => RunFailover(task, backupTask, selectedIndexSystems, ((AbstractQueryParameters)parameters).CorrelationId, session);
			session.HasFailover = (IQueryTask task) => HasFailover(task, selectedIndexSystems, session);
			session.TaskDispatchStarted();
			dispatcher.DispatchQuerySession(session, session.LoadMap);
			session.TaskDispatchCompleted();
			session.AwaitingTasksCompletion();
			if (session.AwaitCompletion(timeout))
			{
				session.TasksCompleted();
				session.ThrowExceptionsIfFailed();
				return BuildWarmupQueryResult(session);
			}
			ULS.SendTraceTag(9196372u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Warmup Query {0} timed out, task status is: {1}, timeout is:  {2}.", new object[3]
			{
				((AbstractQueryParameters)parameters).CorrelationId,
				GetTimeoutInformation(session),
				timeout
			}));
			throw new TimeoutException(string.Format(CultureInfo.InvariantCulture, "Warmup Query timeout: {0}, timeout is: {1}", new object[2] { session, timeout }));
		}
		catch (ThreadAbortException)
		{
			return null;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			flag = true;
			throw Extensions.PreserveStackTrace(ex3);
		}
		finally
		{
			querySessions.CleanupSession(session, !flag);
		}
	}

	public void SecondPass(ExecuteQueryParameters parameters, IndexSystemQueryResult targetResults, ISecondPassDescription secondPassDescription, IList<ConstellationInfo> targets, EventTimer timer, TimeSpan timeout, bool allowPartialResults)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		DescribeResultsParameters val = new DescribeResultsParameters((AbstractQueryParameters)(object)parameters);
		if (((AbstractQueryParameters)val).ExtendedPropertyBag == null)
		{
			((AbstractQueryParameters)val).ExtendedPropertyBag = new Dictionary<string, object>();
		}
		((AbstractQueryParameters)val).ExtendedPropertyBag["AggregationSpecification"] = secondPassDescription.AggregationSpecification;
		if (targetResults.DocSums == null)
		{
			val.DocumentIds = targetResults.ResultSet.GetDocIdList();
			if (!KillSwitch.IsActivated(UseSerializedQueryInDescribeResults, "1/31/2018", "UseSerializedQueryInDescribeResults") && ((AbstractQueryParameters)parameters).SerializedQuery != null)
			{
				((AbstractQueryParameters)val).SerializedQuery = ((AbstractQueryParameters)parameters).SerializedQuery;
			}
			else
			{
				((AbstractQueryParameters)val).Query = ((AbstractQueryParameters)parameters).Query;
			}
			((AbstractQueryParameters)val).RequestFields = ((AbstractQueryParameters)parameters).RequestFields;
			((AbstractQueryParameters)val).TenantId = ((AbstractQueryParameters)parameters).TenantId;
			((AbstractQueryParameters)val).Timeout = timeout;
		}
		ExecuteIndexSystemDescribeResultsParameters val2 = new ExecuteIndexSystemDescribeResultsParameters();
		val2.Parameters = val;
		ExecuteIndexSystemDescribeResultsParameters parameters2 = val2;
		IndexSystemDocSumResult val3 = DescribeResults(parameters2, targets, timer, timeout, allowPartialResults);
		targetResults.AggregationBlobs = val3.AggregationBlobs;
		if (targetResults.DocSums == null)
		{
			targetResults.DocSums = val3.DocSums;
		}
	}

	private IndexSystemQueryResult BuildWarmupQueryResult(QuerySession session)
	{
		if (!(session.Tasks.First() is ExecuteQueryTask<ExecuteWarmupQueryParameters, IndexSystemQueryResult> executeQueryTask))
		{
			ULS.SendTraceTag(9196373u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Invalid task type {0} sent to warmup query result processing.", new object[1] { session.Tasks.First() }));
			return null;
		}
		return executeQueryTask.Result;
	}

	private IEnumerable<IDocSums> ExtractDocSums(QuerySession session)
	{
		foreach (IQueryTask task in session.Tasks)
		{
			if (!(task is ExecuteQueryTask<ExecuteIndexSystemDescribeResultsParameters, IndexSystemDocSumResult> docsumTask))
			{
				ULS.SendTraceTag(9196374u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Task wasn't a describe results request");
			}
			else if (docsumTask.Result == null)
			{
				ULS.SendTraceTag(36459864u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, "Task failed, will have partial result");
			}
			else
			{
				yield return docsumTask.Result.DocSums;
			}
		}
	}

	private IEnumerable<byte[]> ExtractDocSumAggreationResults(QuerySession session)
	{
		foreach (IQueryTask task in session.Tasks)
		{
			if (!(task is ExecuteQueryTask<ExecuteIndexSystemDescribeResultsParameters, IndexSystemDocSumResult> docsumTask))
			{
				ULS.SendTraceTag(17336394u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Task {0} wasn't a describe results request", new object[1] { task.QueryRequestId });
			}
			else
			{
				if (docsumTask.Result == null || docsumTask.Result.AggregationBlobs == null)
				{
					continue;
				}
				foreach (byte[] aggregationBlob in docsumTask.Result.AggregationBlobs)
				{
					yield return aggregationBlob;
				}
			}
		}
	}

	private IDocSums GetDocSums(IndexSystemQueryResult result)
	{
		return result.DocSums;
	}

	private IEnumerable<byte[]> GetAggregationBlobs(IndexSystemQueryResult result)
	{
		return result.AggregationBlobs;
	}

	private IResultSet GetResultSet(IndexSystemQueryResult result)
	{
		return result.ResultSet;
	}

	private IDictionary<string, object> GetPropertyBag(IndexSystemQueryResult result)
	{
		return result.PropertyBag;
	}

	private object GetTimeoutInformation(QuerySession session)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (IQueryTask task in session.Tasks)
		{
			if (!task.IsFinished)
			{
				stringBuilder.AppendFormat("IndexSystem: {0} is not finished, ", task.IndexCell);
			}
			else
			{
				stringBuilder.AppendFormat("IndexSystem: {0} is finished (did fail: {1}), ", task.IndexCell, task.FailCause != null);
			}
		}
		return stringBuilder.ToString(0, stringBuilder.Length - 2);
	}

	private ExecuteQueryTask<ExecuteIndexSystemGraphQueryParameters, ExecuteGraphQueryResult> CreateExecuteGraphQueryTask(QuerySession querysession, ExecuteGraphQueryParameters queryparameters, IIndexCell indexcell, IIndexCellSelection indexcellselection, string indexname, IQueryTask failoversourcetask, string routingId, List<long> validActorIds)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		GenerationId queryGeneration = ((AbstractQueryParameters)queryparameters).QueryGeneration;
		ExecuteIndexSystemGraphQueryParameters val = new ExecuteIndexSystemGraphQueryParameters(((GenerationId)(ref queryGeneration)).AsInt64(), ((AbstractQueryParameters)queryparameters).TenantId, ((AbstractQueryParameters)queryparameters).CorrelationId, queryparameters.UserId, routingId, validActorIds, ((AbstractQueryParameters)queryparameters).ExtendedPropertyBag);
		((AbstractQueryParameters)val).Query = ((AbstractQueryParameters)queryparameters).Query;
		return CreateExecuteQueryTask<ExecuteIndexSystemGraphQueryParameters, ExecuteGraphQueryResult>(querysession, val, indexname, executeGraphQueryTasks, failoversourcetask, indexcell);
	}

	private ExecuteQueryTask<ExecuteIndexSystemDescribeResultsParameters, IndexSystemDocSumResult> CreateDescribeResultsTask(QuerySession session, ExecuteIndexSystemDescribeResultsParameters parameters, string indexName, IQueryTask failoversourceTask, IIndexCell indexCell)
	{
		return CreateExecuteQueryTask<ExecuteIndexSystemDescribeResultsParameters, IndexSystemDocSumResult>(session, parameters, indexName, describeResultsTasks, failoversourceTask, indexCell);
	}

	private ExecuteQueryTask<TParameters, TResult> CreateExecuteQueryTask<TParameters, TResult>(QuerySession session, TParameters parameters, string indexName, ResourcePool<ExecuteQueryTask<TParameters, TResult>> tasks, IQueryTask failoverSourceTask, IIndexCell indexCell) where TParameters : AbstractQueryParameters where TResult : AbstractQueryResult
	{
		ExecuteQueryTask<TParameters, TResult> executeQueryTask = tasks.Get();
		executeQueryTask.RegisterPool(tasks);
		TaskSetup<TParameters, TResult>(session, (AbstractQueryTask<TParameters, TResult>)executeQueryTask, parameters, indexName, indexCell, failoverSourceTask);
		return executeQueryTask;
	}

	private DictionaryFrequencyQueryTask CreateDictionaryFrequencyLookupTask(QuerySession session, DictionaryFrequencyParameters parameters, IIndexCell indexCell, IQueryTask failoverSourceTask)
	{
		DictionaryFrequencyQueryTask dictionaryFrequencyQueryTask = new DictionaryFrequencyQueryTask();
		TaskSetup(session, dictionaryFrequencyQueryTask, parameters, parameters.IndexName, indexCell, failoverSourceTask);
		return dictionaryFrequencyQueryTask;
	}

	private TermStatisticsTask CreateTermStatisticsLookupTask(QuerySession session, TermStatisticsParameters parameters, IIndexCell indexCell, IQueryTask failoverSourceTask)
	{
		TermStatisticsTask termStatisticsTask = new TermStatisticsTask();
		TaskSetup(session, termStatisticsTask, parameters, "FSIndex", indexCell, failoverSourceTask);
		return termStatisticsTask;
	}

	private void TaskSetup<TParameters, TResult>(QuerySession session, AbstractQueryTask<TParameters, TResult> task, TParameters parameters, string indexName, IIndexCell indexCell, IQueryTask failoverSourceTask) where TParameters : class where TResult : class
	{
		task.GroupId = failoverSourceTask?.GroupId ?? Guid.NewGuid();
		task.SessionIteration = failoverSourceTask?.SessionIteration;
		Guid serviceId = queryServices.GetServiceId(indexCell.NodeName);
		task.QueryServiceId = serviceId;
		task.CorrelationId = ULS.CorrelationGetVisibleID();
		task.IndexCell = indexCell;
		task.Request.IndexSystemName = indexCell.IndexSystemName;
		task.Request.IndexNodeName = EncodeIndexNodeName(clientEndpoint, indexCell.NodeName);
		task.Request.IndexName = indexName;
		task.Request.QueryServiceId = task.QueryServiceId;
		task.Request.QueryClientId = task.QueryClientId;
		task.Request.QueryRequestId = task.QueryRequestId;
		task.Request.CorrelationId = task.CorrelationId;
		task.RequestParameters = parameters;
		session.AssignQueryTask(task);
	}

	private void TransferExecuteQueryEventData(QuerySession session, long totalHits, long totalHitsIncludingDuplicates, bool failed)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("ExecuteQuery {0} ", failed ? "failed" : "successful");
		stringBuilder.AppendFormat("BW={0},TD={1},TH={2},THWD={3},n={4}: ", session.TaskCompletionBlockTime, session.TaskDispatchTime, totalHits, totalHitsIncludingDuplicates, session.TaskCount);
		foreach (ExecuteQueryTask<ExecuteQueryParameters, IndexSystemQueryResult> item in session.Tasks.Select((IQueryTask task) => task as ExecuteQueryTask<ExecuteQueryParameters, IndexSystemQueryResult>))
		{
			Verify.NotNull<ExecuteQueryTask<ExecuteQueryParameters, IndexSystemQueryResult>>(item);
			AppendTaskTimings<ExecuteQueryParameters, IndexSystemQueryResult>(stringBuilder, (AbstractQueryTask<ExecuteQueryParameters, IndexSystemQueryResult>)item, success: true);
		}
		foreach (ExecuteQueryTask<ExecuteQueryParameters, IndexSystemQueryResult> item2 in session.FailedTasks.OfType<ExecuteQueryTask<ExecuteQueryParameters, IndexSystemQueryResult>>())
		{
			AppendTaskTimings<ExecuteQueryParameters, IndexSystemQueryResult>(stringBuilder, (AbstractQueryTask<ExecuteQueryParameters, IndexSystemQueryResult>)item2, success: false);
		}
		ULS.SendTraceTag(16823515u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format(stringBuilder.ToString(0, stringBuilder.Length - 1), new object[0]));
	}

	private static void AppendTaskTimings<TParam, TResult>(StringBuilder builder, AbstractQueryTask<TParam, TResult> task, bool success) where TParam : AbstractQueryParameters where TResult : AbstractQueryResult
	{
		string format = "{0}{1},";
		string format2 = "T={0},Q={1},S={2}";
		string format3 = ",TT={0},IQ={1},IS={2}";
		builder.Append("(");
		if (task.IndexCell != null)
		{
			builder.AppendFormat(format, success ? "" : "FAILEDTASK,", task.IndexCell.Name);
		}
		builder.AppendFormat(format2, task.IndexCellSpentTime, task.ExecutionQueueTime, task.IndexCellSendTime);
		if (task.Result != null && task is ExecuteQueryTask<ExecuteQueryParameters, IndexSystemQueryResult> executeQueryTask)
		{
			builder.AppendFormat(format3, executeQueryTask.IndexCellSpentTime - executeQueryTask.Result.IndexSystemTime - ((AbstractQueryResult)executeQueryTask.Result).ExecutionQueueTime - ((AbstractQueryResult)executeQueryTask.Result).ReturnQueueTime, ((AbstractQueryResult)executeQueryTask.Result).ExecutionQueueTime, executeQueryTask.Result.IndexSystemTime);
		}
		builder.Append("),");
	}

	private static string EncodeIndexNodeName(string clientEndpoint, string serverEndpoint)
	{
		return string.Format("{0}{1}{2}", clientEndpoint, "##", serverEndpoint);
	}

	internal static string GetClientEndpoint(string encodedIndexNodeName)
	{
		if (string.IsNullOrEmpty(encodedIndexNodeName))
		{
			throw new ArgumentException("Argument is null or empty", "encodedIndexNodeName");
		}
		int num = encodedIndexNodeName.IndexOf("##", StringComparison.Ordinal);
		if (num == -1)
		{
			throw new ArgumentException("Argument has illegal format", "encodedIndexNodeName");
		}
		return encodedIndexNodeName.Substring(0, num);
	}

	internal static string GetClientName(string encodedIndexNodeName)
	{
		if (string.IsNullOrEmpty(encodedIndexNodeName))
		{
			throw new ArgumentException("Argument is null or empty", "encodedIndexNodeName");
		}
		string[] array = encodedIndexNodeName.Split('/');
		if (array.Length < 5)
		{
			throw new ArgumentException("Argument has illegal format", "encodedIndexNodeName");
		}
		return $"{array[2]}_{array[4]}";
	}

	internal static string GetServiceEndpoint(string encodedIndexNodeName)
	{
		if (string.IsNullOrEmpty(encodedIndexNodeName))
		{
			throw new ArgumentException("Argument is null or empty", "encodedIndexNodeName");
		}
		int num = encodedIndexNodeName.IndexOf("##", StringComparison.Ordinal);
		if (num == -1)
		{
			throw new ArgumentException("Argument has illegal format", "encodedIndexNodeName");
		}
		return encodedIndexNodeName.Substring(num + "##".Length);
	}
}
