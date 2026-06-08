using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.HealthCheck;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.GraphQueryModel;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;
using no.fast.cheetah;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class QueryExecutor : IQueryExecutor
{
	private const int ExecuteQueryTaskPoolSize = 50;

	private const int ExecuteGraphQueryTaskPoolSize = 50;

	private const int DescribeResultsTaskPoolSize = 50;

	private static readonly LogContext log = new LogContext(typeof(QueryExecutor));

	private readonly LogContext graphLogContext = new LogContext("[ GraphQueryExecutor ] ");

	private readonly ResourcePool<ExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>> executeQueryTasks = new ResourcePool<ExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>>(50, () => new ExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>(), delegate(ExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2> task)
	{
		task.Clear();
	}, delegate(ExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2> task)
	{
		task.Clear();
	});

	private readonly ResourcePool<ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>> executeGraphQueryTasks = new ResourcePool<ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>>(50, () => new ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>(), delegate(ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult> task)
	{
		task.Clear();
	}, delegate(ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult> task)
	{
		task.Clear();
	});

	private readonly ResourcePool<DescribeResultsTask> describeResultsTasks = new ResourcePool<DescribeResultsTask>(50, () => new DescribeResultsTask(), delegate(DescribeResultsTask task)
	{
		task.Clear();
	}, delegate(DescribeResultsTask task)
	{
		task.Clear();
	});

	private readonly ResourcePool<ExecuteQueryTask<ExecuteWarmupQueryParameters, ExecuteQueryResult2>> executeWarmupQueryTasks = new ResourcePool<ExecuteQueryTask<ExecuteWarmupQueryParameters, ExecuteQueryResult2>>(50, () => new ExecuteQueryTask<ExecuteWarmupQueryParameters, ExecuteQueryResult2>(), delegate(ExecuteQueryTask<ExecuteWarmupQueryParameters, ExecuteQueryResult2> task)
	{
		task.Clear();
	}, delegate(ExecuteQueryTask<ExecuteWarmupQueryParameters, ExecuteQueryResult2> task)
	{
		task.Clear();
	});

	private readonly QueryStatistics statistics = new QueryStatistics();

	private readonly QuerySessions querySessions;

	private readonly IndexNodeQueryServices queryServices;

	private readonly QueryRequestDispatcher dispatcher;

	private readonly IndexNodeQueryClient queryClient;

	private readonly Guid clientId = Guid.NewGuid();

	private readonly byte[] emptyGraphResult = Packer.Pack((ICheetahMessage)new GraphResult(Guid.Empty, 0L, 0, 0L, 0L, new byte[0]));

	public IIndexNodeQueryClient Client => (IIndexNodeQueryClient)(object)queryClient;

	public IndexNodeQueryServices QueryServices => queryServices;

	public IComponentHealthService HealthService => (IComponentHealthService)(object)statistics;

	public string ConstellationName { get; set; }

	public QueryExecutor(MarsLookupComponent component, IndexNodeQueryServices.ResetStatesForNode nodeResetter)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected O, but got Unknown
		querySessions = new QuerySessions(clientId);
		queryServices = new IndexNodeQueryServices(querySessions, nodeResetter);
		queryClient = new IndexNodeQueryClient(clientId, querySessions, component);
		dispatcher = new QueryRequestDispatcher(queryServices, encodedNodeName: false);
	}

	internal int GetQuerySessionPoolSize()
	{
		return querySessions.CurrentSessionPoolSize();
	}

	private void TaskSetup<TParameters, TResult>(QuerySession session, Guid correlationId, AbstractQueryTask<TParameters, TResult> task, TParameters parameters, IIndexCell target, string indexName, IQueryTask failoverSourceTask) where TParameters : class where TResult : class
	{
		task.GroupId = failoverSourceTask?.GroupId ?? Guid.NewGuid();
		task.SessionIteration = failoverSourceTask?.SessionIteration;
		task.QueryServiceId = queryServices.GetServiceId(target.NodeName);
		task.CorrelationId = correlationId;
		task.SetRequestTarget(target, indexName);
		task.RequestParameters = parameters;
		task.IndexCell = target;
		session.AssignQueryTask(task);
	}

	public QueryResult ExecuteQuery(ExecuteQueryParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, IRefinerManager refinerHandler, EventTimer timer, RequestLoadMap loadMap, bool allowParialResults, out ISecondPassDescription secondPhaseDescription)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		bool flag = false;
		QuerySession session = querySessions.CreateSession();
		session.ProcessingOperation = MarsLookupUtils.OperationType.QueryExecution;
		session.LoadMap = loadMap;
		session.AllowPartialResults = allowParialResults;
		QueryResult val = null;
		try
		{
			statistics.ExecuteQueryInitiated(((AbstractQueryParameters)parameters).CorrelationId, ((AbstractQueryParameters)parameters).TenantId);
			parameters.IsDistributed = indexCells.ActiveCellsCount > 1;
			parameters.SortSpecification = (string.IsNullOrEmpty(parameters.SortSpecification) ? "-[rank] +[docid]" : parameters.SortSpecification);
			ExecuteQueryParameters val2 = new ExecuteQueryParameters(parameters);
			if (val2.IsDistributed)
			{
				val2.TrimHits += val2.TrimOffset;
				val2.TrimOffset = 0L;
			}
			foreach (IIndexCell cell in indexCells.Cells)
			{
				CreateExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>(session, val2, cell, indexCells, "FSIndex", executeQueryTasks, (IQueryTask)null);
			}
			Func<IIndexCell, IQueryTask, IQueryTask> backupTask = (IIndexCell c, IQueryTask t) => CreateExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>(session, parameters, c, indexCells, "FSIndex", executeQueryTasks, t);
			session.Failover = (IQueryTask task) => RunFailover(task, backupTask, indexCells, ((AbstractQueryParameters)parameters).CorrelationId, loadMap, dispatcher);
			session.HasFailover = (IQueryTask task) => HasFailover(task, indexCells, loadMap, QueryServices);
			session.TaskDispatchStarted();
			dispatcher.DispatchQuerySession(session, loadMap);
			session.TaskDispatchCompleted();
			session.AwaitingTasksCompletion();
			if (session.AwaitCompletion(timeout))
			{
				session.TasksCompleted();
				session.ThrowExceptionsIfFailed();
				val = BuildQueryResult(parameters, session, refinerHandler, timer, out secondPhaseDescription);
				if (val != null && session.IsPartial)
				{
					val.IsPartial = true;
				}
				return val;
			}
			ULS.SendTraceTag(2401222u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query {0} timed out, task status is: {1}, timeout is:  {2}.", new object[3]
			{
				((AbstractQueryParameters)parameters).CorrelationId,
				GetTimeoutInformation(session),
				timeout
			}));
			throw new TimeoutException($"Query timeout: {session}, timeout is: {timeout}");
		}
		catch (ThreadAbortException)
		{
			secondPhaseDescription = null;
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
			long totalHits = ((val == null) ? 0 : val.TotalResults);
			long totalHitsIncludingDuplicates = ((val == null) ? 0 : val.TotalResultsIncludingDuplicates);
			bool failed = val == null;
			TransferExecuteQueryEventData(((AbstractQueryParameters)parameters).CorrelationId, session, timer, totalHits, totalHitsIncludingDuplicates, failed);
			querySessions.CleanupSession(session, !flag);
		}
	}

	public GraphQueryResult ExecuteGraphQuery(ExecuteGraphQueryParameters parameters, IIndexCellSelector indexCellSelector, IIndexCellSelection indexCells, TimeSpan timeout, List<long> validActorIds, RequestLoadMap loadMap)
	{
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected O, but got Unknown
		bool flag = false;
		byte[] query = ((AbstractQueryParameters)parameters).Query;
		IQuery val = Packer.UnpackQuery(query);
		GraphQueryResult result = null;
		QuerySession session = querySessions.CreateSession();
		session.ProcessingOperation = MarsLookupUtils.OperationType.GraphQueryExecution;
		session.LoadMap = loadMap;
		GraphQueryVisitor<ExecuteGraphQueryParameters> graphQueryVisitor = new GraphQueryVisitor<ExecuteGraphQueryParameters>((GraphQueryVisitor<ExecuteGraphQueryParameters>.CreateGraphQueryTask)CreateExecuteQueryTask, session, indexCellSelector, parameters, val, executeGraphQueryTasks, validActorIds, loadMap);
		val.Accept((IGraphQueryModelVisitor)(object)graphQueryVisitor);
		try
		{
			statistics.ExecuteQueryInitiated(((AbstractQueryParameters)parameters).CorrelationId, ((AbstractQueryParameters)parameters).TenantId);
			Func<IIndexCell, IQueryTask, IQueryTask> backupTask = delegate(IIndexCell failoverCell, IQueryTask failedTask)
			{
				ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult> executeQueryTask = CreateExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>(session, ((ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>)failedTask).RequestParameters, failoverCell, indexCells, "GraphIndex", executeGraphQueryTasks, failedTask);
				int num = graphQueryVisitor.QueryTasksMap[failedTask.QueryRequestId];
				graphQueryVisitor.QueryTasks[num] = executeQueryTask;
				graphQueryVisitor.QueryTasksMap.Remove(failedTask.QueryRequestId);
				graphQueryVisitor.QueryTasksMap[executeQueryTask.QueryRequestId] = num;
				ULS.SendTraceTag(5022868u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, graphLogContext.Format("Query failover task created - failed request id - {0}, failed cell - {1}, failovers request id - {2}, failover cell - {3}, reason - {4}", new object[5]
				{
					failedTask.QueryRequestId,
					failedTask.IndexCell.Name,
					executeQueryTask.QueryRequestId,
					executeQueryTask.IndexCell.Name,
					failedTask.FailCause
				}));
				return executeQueryTask;
			};
			session.Failover = (IQueryTask task) => RunFailover(task, backupTask, indexCells, ((AbstractQueryParameters)parameters).CorrelationId, loadMap, dispatcher);
			session.HasFailover = (IQueryTask task) => HasFailover(task, indexCells, loadMap, QueryServices);
			session.TaskDispatchStarted();
			dispatcher.DispatchQuerySession(session, loadMap);
			session.TaskDispatchCompleted();
			foreach (IQueryTask item in session.AllTasks.Where((IQueryTask task) => task.SkipTask))
			{
				ExecuteGraphQueryResult val2 = new ExecuteGraphQueryResult(item.Request);
				val2.SerializedQueryResult = emptyGraphResult;
				item.Complete((IIndexNodeQueryResult)(object)val2);
			}
			session.AwaitingTasksCompletion();
			if (session.AwaitCompletion(timeout))
			{
				session.TasksCompleted();
				session.ThrowExceptionsIfFailed();
				result = QueryExecutor.MergeGraphQueryResult<ExecuteGraphQueryParameters>(graphQueryVisitor, val, graphLogContext);
				return result;
			}
			ULS.SendTraceTag(3678349u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format(graphLogContext.Format("Graph Query {0} timed out, task status is: {1}, timeout is:  {2}.", new object[3]
			{
				((AbstractQueryParameters)parameters).CorrelationId,
				GetTimeoutInformation(session),
				timeout
			}), new object[0]));
			throw new TimeoutException(string.Format(CultureInfo.InvariantCulture, "Query has timed out: Session: {0}, timeout is: {1}", new object[2] { session, timeout }));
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
			TransferExecuteGraphQueryEventData(((AbstractQueryParameters)parameters).CorrelationId, result, session);
			statistics.ExecuteQueryFinished(((AbstractQueryParameters)parameters).CorrelationId, ((AbstractQueryParameters)parameters).TenantId, ((AbstractQueryParameters)parameters).ExtendedPropertyBag, session);
			querySessions.CleanupSession(session, !flag);
		}
	}

	internal static GraphQueryResult MergeGraphQueryResult<TParameter>(GraphQueryVisitor<TParameter> graphQueryVisitor, IQuery queryTree, LogContext logContext) where TParameter : ExecuteGraphQueryParameters
	{
		ULS.SendTraceTag(5022869u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, logContext.Format("All query tasks completed, start merging results.", new object[0]));
		GraphResultMergerVisitor<TParameter> graphResultMergerVisitor = new GraphResultMergerVisitor<TParameter>(graphQueryVisitor.QueryTasks);
		queryTree.Accept((IGraphQueryModelVisitor)(object)graphResultMergerVisitor);
		GraphQueryResult graphResult = graphResultMergerVisitor.GraphResult;
		ULS.SendTraceTag(5022870u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, logContext.Format("Merging results finished successfully.", new object[0]));
		return graphResult;
	}

	public QueryResult ExecuteWarmupQuery(ExecuteWarmupQueryParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, EventTimer timer, RequestLoadMap loadMap)
	{
		return DoWarmupQuery(parameters, indexCells, timeout, loadMap, BuildWarmupQueryResult);
	}

	private T DoWarmupQuery<T>(ExecuteWarmupQueryParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, RequestLoadMap loadMap, Func<QuerySession, T> buildResult) where T : class
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		bool flag = false;
		QuerySession querySession = querySessions.CreateSession();
		querySession.ProcessingOperation = MarsLookupUtils.OperationType.CacheWarmup;
		querySession.LoadMap = loadMap;
		querySession.Failover = null;
		try
		{
			ExecuteWarmupQueryParameters parameters2 = new ExecuteWarmupQueryParameters(parameters);
			foreach (IIndexCell cell in indexCells.Cells)
			{
				CreateExecuteQueryTask<ExecuteWarmupQueryParameters, ExecuteQueryResult2>(querySession, parameters2, cell, indexCells, "FSIndex", executeWarmupQueryTasks, (IQueryTask)null);
			}
			querySession.TaskDispatchStarted();
			dispatcher.DispatchQuerySession(querySession, loadMap);
			querySession.TaskDispatchCompleted();
			querySession.AwaitingTasksCompletion();
			if (querySession.AwaitCompletion(timeout))
			{
				querySession.TasksCompleted();
				querySession.ThrowExceptionsIfFailed();
				return buildResult(querySession);
			}
			ULS.SendTraceTag(5014529u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Warmup Query {0} timed out, task status is: {1}, timeout is:  {2}.", new object[3]
			{
				((AbstractQueryParameters)parameters).CorrelationId,
				GetTimeoutInformation(querySession),
				timeout
			}));
			throw new TimeoutException(string.Format(CultureInfo.InvariantCulture, "Warmup Query timeout: {0}, timeout is: {1}", new object[2] { querySession, timeout }));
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
			querySessions.CleanupSession(querySession, !flag);
		}
	}

	public IndexSystemQueryResult ExecuteIndexLookup(ExecuteQueryParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, IRefinerManager refinerHandler, EventTimer timer, RequestLoadMap loadMap, bool allowPartialResults, out ISecondPassDescription secondPhaseDescription)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		bool flag = false;
		QuerySession session = querySessions.CreateSession();
		session.ProcessingOperation = MarsLookupUtils.OperationType.QueryExecution;
		session.LoadMap = loadMap;
		session.AllowPartialResults = allowPartialResults;
		IndexSystemQueryResult val = null;
		try
		{
			statistics.ExecuteQueryInitiated(((AbstractQueryParameters)parameters).CorrelationId, ((AbstractQueryParameters)parameters).TenantId);
			parameters.IsDistributed = indexCells.ActiveCellsCount > 1;
			parameters.SortSpecification = (string.IsNullOrEmpty(parameters.SortSpecification) ? "-[rank] +[docid]" : parameters.SortSpecification);
			ExecuteQueryParameters val2 = new ExecuteQueryParameters(parameters);
			if (val2.IsDistributed)
			{
				val2.TrimHits += val2.TrimOffset;
				val2.TrimOffset = 0L;
			}
			foreach (IIndexCell cell in indexCells.Cells)
			{
				CreateExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>(session, val2, cell, indexCells, "FSIndex", executeQueryTasks, (IQueryTask)null);
			}
			Func<IIndexCell, IQueryTask, IQueryTask> backupTask = (IIndexCell c, IQueryTask t) => CreateExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>(session, parameters, c, indexCells, "FSIndex", executeQueryTasks, t);
			session.Failover = (IQueryTask task) => RunFailover(task, backupTask, indexCells, ((AbstractQueryParameters)parameters).CorrelationId, loadMap, dispatcher);
			session.HasFailover = (IQueryTask task) => HasFailover(task, indexCells, loadMap, QueryServices);
			session.TaskDispatchStarted();
			dispatcher.DispatchQuerySession(session, loadMap);
			session.TaskDispatchCompleted();
			session.AwaitingTasksCompletion();
			if (session.AwaitCompletion(timeout))
			{
				session.TasksCompleted();
				session.ThrowExceptionsIfFailed();
				val = QueryExecutor.MergeQueryResult<ExecuteQueryResult2>(parameters, session, timer, (Func<ExecuteQueryResult2, IDictionary<string, object>>)GetQueryResult2PropertyBag, (Func<ExecuteQueryResult2, IResultSet>)GetQueryResult2ResultSet, (Func<ExecuteQueryResult2, IEnumerable<byte[]>>)GetQueryResult2AggregationBlobs, (Func<ExecuteQueryResult2, IDocSums>)GetQueryResult2DocSums, out secondPhaseDescription);
				if (val != null && session.IsPartial)
				{
					((AbstractQueryResult)val).IsPartial = true;
				}
				return val;
			}
			ULS.SendTraceTag(8754704u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query {0} timed out, task status is: {1}, timeout is:  {2}.", new object[3]
			{
				((AbstractQueryParameters)parameters).CorrelationId,
				GetTimeoutInformation(session),
				timeout
			}));
			throw new TimeoutException($"Query timeout: {session}, timeout is: {timeout}");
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
			long totalHits = ((val != null && val.ResultSet != null) ? val.ResultSet.NumResults : 0);
			long totalHitsIncludingDuplicates = ((val != null && val.ResultSet != null) ? val.ResultSet.TotalIncludingDuplicates : 0);
			bool failed = val == null;
			TransferExecuteQueryEventData(((AbstractQueryParameters)parameters).CorrelationId, session, timer, totalHits, totalHitsIncludingDuplicates, failed);
			querySessions.CleanupSession(session, !flag);
		}
		return null;
	}

	public IndexSystemDocSumResult ExecuteDescribeResults(DescribeResultsParameters parameters, ISecondPassDescription mergeDescription, TimeSpan timeout, EventTimer timer, IIndexCellSelection cellSelection, RequestLoadMap loadMap)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		MergedDocSumResult docSums = GetDocSums((AbstractQueryParameters)(object)parameters, mergeDescription, timeout, timer, cellSelection, loadMap, allowPartialResults: false);
		IndexSystemDocSumResult val = new IndexSystemDocSumResult();
		val.DocSums = docSums.MergedResult;
		val.AggregationBlobs = docSums.AggregationBlobs;
		return val;
	}

	public IndexSystemQueryResult ExecuteIndexWarmup(ExecuteWarmupQueryParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, EventTimer timer, RequestLoadMap loadMap)
	{
		return DoWarmupQuery(parameters, indexCells, timeout, loadMap, BuildIndexSystemWarmupResult);
	}

	private void TransferExecuteGraphQueryEventData(Guid correlationId, GraphQueryResult result, QuerySession session)
	{
		long num = 0L;
		long val = 0L;
		long num2 = 0L;
		long val2 = 0L;
		long val3 = 0L;
		foreach (IQueryTask task in session.Tasks)
		{
			ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult> executeQueryTask = task as ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>;
			Verify.NotNull<ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>>(executeQueryTask);
			long num3 = 0L;
			long num4 = 0L;
			if (executeQueryTask.Result != null)
			{
				num3 = ((AbstractQueryResult)executeQueryTask.Result).ReturnQueueTime + ((AbstractQueryResult)executeQueryTask.Result).ExecutionQueueTime;
				num4 = executeQueryTask.Result.TotalIndexTime + ((AbstractQueryResult)executeQueryTask.Result).ExecutionQueueTime;
			}
			num += task.ExecutionQueueTime + num3;
			long val4 = task.IndexCellSpentTime - num4;
			val = Math.Max(val4, val);
			if (executeQueryTask.Result != null)
			{
				num2 += executeQueryTask.Result.ByteSize;
				val2 = Math.Max(val2, executeQueryTask.Result.IndexLookupTime);
				val3 = Math.Max(val3, executeQueryTask.Result.DocSumTime);
			}
		}
		long num5 = ((result == null) ? 0 : result.NumResults);
		long num6 = num5;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("ExecuteGraphQuery timings for {0} execution, ", (result == null) ? "failed" : "successful");
		stringBuilder.AppendFormat("task dispatch {0} ms, blocked waiting {1} ms, total hits: {2}, with dupes: {3}, bytes received: {4}, {5} tasks: ", session.TaskDispatchTime, session.TaskCompletionBlockTime, num5, num6, num2, session.TaskCount);
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.AppendFormat("ExecuteGraphQuery {0} ", (result == null) ? "failed" : "successful");
		stringBuilder2.AppendFormat("BW={0},TD={1},TH={2},THWD={3},B={4},n={5}: ", session.TaskCompletionBlockTime, session.TaskDispatchTime, num5, num6, num2, session.TaskCount);
		foreach (ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult> item in session.Tasks.Select((IQueryTask task) => task as ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>))
		{
			Verify.NotNull<ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>>(item);
			AppendTaskTimings<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>(stringBuilder, (AbstractQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>)item, success: true, finePrint: true);
			AppendTaskTimings<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>(stringBuilder2, (AbstractQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>)item, success: true, finePrint: false);
		}
		foreach (ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult> item2 in session.FailedTasks.OfType<ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>>())
		{
			AppendTaskTimings<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>(stringBuilder, (AbstractQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>)item2, success: false, finePrint: true);
			AppendTaskTimings<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>(stringBuilder2, (AbstractQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult>)item2, success: true, finePrint: false);
		}
		ULS.SendTraceTag(5903700u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, graphLogContext.Format(stringBuilder.ToString(0, stringBuilder.Length - 1), new object[0]));
		ULS.SendTraceTag(5903701u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, graphLogContext.Format(stringBuilder2.ToString(0, stringBuilder2.Length - 1), new object[0]));
	}

	private void TransferExecuteQueryEventData(Guid correlationId, QuerySession session, EventTimer timer, long totalHits, long totalHitsIncludingDuplicates, bool failed)
	{
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		long num4 = 0L;
		long num5 = 0L;
		foreach (IQueryTask task in session.Tasks)
		{
			ExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2> executeQueryTask = task as ExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>;
			Verify.NotNull<ExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>>(executeQueryTask);
			long num6 = 0L;
			long num7 = 0L;
			if (executeQueryTask.Result != null)
			{
				num6 = ((AbstractQueryResult)executeQueryTask.Result).ReturnQueueTime + ((AbstractQueryResult)executeQueryTask.Result).ExecutionQueueTime;
				num7 = executeQueryTask.Result.TotalIndexTime + ((AbstractQueryResult)executeQueryTask.Result).ExecutionQueueTime;
			}
			num += task.ExecutionQueueTime + num6;
			long val = task.IndexCellSpentTime - num7;
			num2 = Math.Max(val, num2);
			if (executeQueryTask.Result != null)
			{
				num3 += executeQueryTask.Result.ByteSize;
				num4 = Math.Max(num4, executeQueryTask.Result.IndexLookupTime);
				num5 = Math.Max(num5, executeQueryTask.Result.DocSumTime);
			}
		}
		int num8 = Math.Max(1, session.TaskCount);
		long averageQueryTaskQueuingMilliseconds = num / num8;
		timer.AddEventData(session.TaskCount, averageQueryTaskQueuingMilliseconds, num2, num4, num5, totalHits, totalHitsIncludingDuplicates, num3);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("ExecuteQuery timings for {0} execution, ", failed ? "failed" : "successful");
		stringBuilder.AppendFormat("task dispatch {0} ms, blocked waiting {1} ms, total hits: {2}, with dupes: {3}, bytes received: {4}, {5} tasks: ", session.TaskDispatchTime, session.TaskCompletionBlockTime, totalHits, totalHitsIncludingDuplicates, num3, session.TaskCount);
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.AppendFormat("ExecuteQuery {0} ", failed ? "failed" : "successful");
		stringBuilder2.AppendFormat("BW={0},TD={1},TH={2},THWD={3},B={4},n={5}: ", session.TaskCompletionBlockTime, session.TaskDispatchTime, totalHits, totalHitsIncludingDuplicates, num3, session.TaskCount);
		foreach (ExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2> item in session.Tasks.Select((IQueryTask task) => task as ExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>))
		{
			Verify.NotNull<ExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>>(item);
			AppendTaskTimings<ExecuteQueryParameters, ExecuteQueryResult2>(stringBuilder, (AbstractQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>)item, success: true, finePrint: true);
			AppendTaskTimings<ExecuteQueryParameters, ExecuteQueryResult2>(stringBuilder2, (AbstractQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>)item, success: true, finePrint: false);
		}
		foreach (ExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2> item2 in session.FailedTasks.OfType<ExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>>())
		{
			AppendTaskTimings<ExecuteQueryParameters, ExecuteQueryResult2>(stringBuilder, (AbstractQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>)item2, success: false, finePrint: true);
			AppendTaskTimings<ExecuteQueryParameters, ExecuteQueryResult2>(stringBuilder2, (AbstractQueryTask<ExecuteQueryParameters, ExecuteQueryResult2>)item2, success: true, finePrint: false);
		}
		ULS.SendTraceTag(2401223u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format(stringBuilder.ToString(0, stringBuilder.Length - 1), new object[0]));
		ULS.SendTraceTag(4321350u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format(stringBuilder2.ToString(0, stringBuilder2.Length - 1), new object[0]));
	}

	private ExecuteQueryTask<TParameters, TResult> CreateExecuteQueryTask<TParameters, TResult>(QuerySession session, TParameters parameters, IIndexCell indexCell, IIndexCellSelection selection, string indexName, ResourcePool<ExecuteQueryTask<TParameters, TResult>> tasks, IQueryTask failoverSourceTask) where TParameters : AbstractQueryParameters where TResult : AbstractQueryResult
	{
		if (!queryServices.HasLookupService(indexCell.NodeName))
		{
			IIndexCell failoverCell = selection.GetFailoverCell(indexCell);
			if (failoverCell != null)
			{
				ULS.SendTraceTag(2401224u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("No query service injected for {0}, switching to {1}", new object[2] { indexCell, failoverCell }));
				return CreateExecuteQueryTask(session, parameters, failoverCell, selection, indexName, tasks, failoverSourceTask);
			}
		}
		ExecuteQueryTask<TParameters, TResult> executeQueryTask = tasks.Get();
		executeQueryTask.RegisterPool(tasks);
		TaskSetup<TParameters, TResult>(session, ((AbstractQueryParameters)parameters).CorrelationId, (AbstractQueryTask<TParameters, TResult>)executeQueryTask, parameters, indexCell, indexName, failoverSourceTask);
		return executeQueryTask;
	}

	private QueryResult BuildWarmupQueryResult(QuerySession session)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		if (!(session.Tasks.First() is ExecuteQueryTask<ExecuteWarmupQueryParameters, ExecuteQueryResult2>))
		{
			ULS.SendTraceTag(5014530u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Invalid task type {0} sent to warmup query result processing.", new object[1] { session.Tasks.First() }));
			return null;
		}
		QueryResult val = new QueryResult();
		val.TotalResults = 0L;
		val.TotalResultsIncludingDuplicates = 0L;
		val.DocIds = new long[0];
		val.Ranks = new float[0];
		val.FieldResults = null;
		val.CollapseValues = (ICollapseValues[])(object)new ICollapseValues[0];
		val.CollapsingStatuses = new bool[0];
		val.SimpleQueryMode = false;
		return val;
	}

	private IndexSystemQueryResult BuildIndexSystemWarmupResult(QuerySession session)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		if (!(session.Tasks.First() is ExecuteQueryTask<ExecuteWarmupQueryParameters, ExecuteQueryResult2> executeQueryTask))
		{
			ULS.SendTraceTag(9196375u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Invalid task type {0} sent to warmup query result processing.", new object[1] { session.Tasks.First() }));
			return null;
		}
		IndexSystemQueryResult val = new IndexSystemQueryResult();
		Guid correlationId = executeQueryTask.CorrelationId;
		GenerationId queryGeneration = ((AbstractQueryParameters)executeQueryTask.RequestParameters).QueryGeneration;
		long num = ((GenerationId)(ref queryGeneration)).AsInt64();
		GenerationId queryGeneration2 = ((AbstractQueryParameters)executeQueryTask.RequestParameters).QueryGeneration;
		val.ResultSet = (IResultSet)new ResultSet(correlationId, 0, 0, 0, num, ((GenerationId)(ref queryGeneration2)).AsInt64());
		return val;
	}

	private static bool IsSimpleQueryMode(IDictionary<string, object> propertyBag)
	{
		if (propertyBag.ContainsKey("query_mode"))
		{
			return string.Equals((string)propertyBag["query_mode"], "simple", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private QueryResult BuildQueryResult(ExecuteQueryParameters parameters, QuerySession session, IRefinerManager refinerHandler, EventTimer eventTimer, out ISecondPassDescription secondPhaseDescription)
	{
		IndexSystemQueryResult indexSystemQueryResult = QueryExecutor.MergeQueryResult<ExecuteQueryResult2>(parameters, session, eventTimer, (Func<ExecuteQueryResult2, IDictionary<string, object>>)GetQueryResult2PropertyBag, (Func<ExecuteQueryResult2, IResultSet>)GetQueryResult2ResultSet, (Func<ExecuteQueryResult2, IEnumerable<byte[]>>)GetQueryResult2AggregationBlobs, (Func<ExecuteQueryResult2, IDocSums>)GetQueryResult2DocSums, out secondPhaseDescription);
		return BuildQueryResult(indexSystemQueryResult, refinerHandler, eventTimer, secondPhaseDescription, ((AbstractQueryParameters)parameters).RequestFields, parameters.EnableRankLog);
	}

	private IDocSums GetQueryResult2DocSums(ExecuteQueryResult2 result)
	{
		return result.GetDocSums();
	}

	private IEnumerable<byte[]> GetQueryResult2AggregationBlobs(ExecuteQueryResult2 result)
	{
		return new byte[1][] { result.AggregationData };
	}

	private IResultSet GetQueryResult2ResultSet(ExecuteQueryResult2 result)
	{
		return result.GetResultSet();
	}

	private IDictionary<string, object> GetQueryResult2PropertyBag(ExecuteQueryResult2 result)
	{
		return result.PropertyBag;
	}

	internal static IndexSystemQueryResult MergeQueryResult<T>(ExecuteQueryParameters parameters, QuerySession session, EventTimer eventTimer, Func<T, IDictionary<string, object>> GetPropertyBag, Func<T, IResultSet> GetResultSet, Func<T, IEnumerable<byte[]>> GetAggregationData, Func<T, IDocSums> GetDocSums, out ISecondPassDescription secondPhaseDescription) where T : AbstractQueryResult
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		eventTimer.StartFirstPassMerge();
		secondPhaseDescription = null;
		IndexSystemQueryResult val = new IndexSystemQueryResult();
		if (session.NeedsMerge)
		{
			MergedQueryResult mergedQueryResult = new MergedQueryResult();
			mergedQueryResult.Parameters = parameters;
			bool flag = false;
			bool flag2 = false;
			foreach (IQueryTask allTask in session.AllTasks)
			{
				if (!allTask.IsFailed)
				{
					T executeQueryResult = GetExecuteQueryResult<ExecuteQueryParameters, T>(allTask);
					if (executeQueryResult == null)
					{
						ULS.SendTraceTag(2401225u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query task {0} does not contain results", new object[1] { allTask }));
					}
					else
					{
						flag |= IsSimpleQueryMode(GetPropertyBag(executeQueryResult));
						flag2 |= ((AbstractQueryResult)executeQueryResult).IsPartial;
						mergedQueryResult.AddResult(allTask.IndexCell, GetResultSet(executeQueryResult), GetAggregationData(executeQueryResult), parameters.ForceEarlyDocSumsRetrieval ? GetDocSums(executeQueryResult) : null);
					}
				}
				else
				{
					ULS.SendTraceTag(20321299u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query task {0} was a failed task", new object[1] { allTask }));
				}
			}
			mergedQueryResult.Parameters = parameters;
			mergedQueryResult.PerformMerge();
			eventTimer.StopFirstPassMerge();
			secondPhaseDescription = mergedQueryResult.GenerateSecondPassDescription(session.AllTasks.Count());
			val.ResultSet = mergedQueryResult.MergedResults;
			val.AggregationBlobs = mergedQueryResult.AggregationBlobs;
			val.DocSums = mergedQueryResult.MergedDocSums;
			val.SimpleQueryMode = flag;
			((AbstractQueryResult)val).IsPartial = flag2;
		}
		else
		{
			IQueryTask queryTask = session.Tasks.Single();
			if (!queryTask.IsFailed)
			{
				T executeQueryResult2 = GetExecuteQueryResult<ExecuteQueryParameters, T>(queryTask);
				if (executeQueryResult2 == null)
				{
					ULS.SendTraceTag(20321300u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Single query task {0} does not contain results", new object[1] { queryTask }));
				}
				else
				{
					val.SimpleQueryMode = IsSimpleQueryMode(GetPropertyBag(executeQueryResult2));
					((AbstractQueryResult)val).IsPartial = ((AbstractQueryResult)executeQueryResult2).IsPartial;
					val.ResultSet = GetResultSet(executeQueryResult2);
					session.AllTasks.Select((IQueryTask t) => t.IndexCell).ToList();
					secondPhaseDescription = new NoDocSumsSecondPass(session.AllTasks.Select((IQueryTask t) => t.IndexCell), val.ResultSet.QueriedGeneration, session.AllTasks.Count());
					if (GetAggregationData(executeQueryResult2) != null)
					{
						val.AggregationBlobs = GetAggregationData(executeQueryResult2);
					}
					if (val.ResultSet != null && val.ResultSet.Results.Count > 0)
					{
						val.DocSums = GetDocSums(executeQueryResult2);
					}
				}
			}
			else
			{
				ULS.SendTraceTag(20321301u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Single query task {0} was a failed task", new object[1] { queryTask.ToString() }));
			}
		}
		return val;
	}

	public static QueryResult BuildQueryResult(IndexSystemQueryResult indexSystemQueryResult, IRefinerManager refinerHandler, EventTimer eventTimer, ISecondPassDescription secondPhaseDescription, IList<FieldSpec> requestFields, bool enableRankLog)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		QueryResult val = new QueryResult();
		val.SimpleQueryMode = indexSystemQueryResult.SimpleQueryMode;
		val.IsPartial = ((AbstractQueryResult)indexSystemQueryResult).IsPartial;
		QueryResult result = val;
		ResultUtils.LoadFirstPassResults(result, indexSystemQueryResult.ResultSet, requestFields, enableRankLog);
		string aggregationSpecification = ResultUtils.LoadRefiners(result, refinerHandler, indexSystemQueryResult.AggregationBlobs, ref eventTimer);
		if (secondPhaseDescription != null)
		{
			secondPhaseDescription.AggregationSpecification = aggregationSpecification;
		}
		if (indexSystemQueryResult.DocSums != null)
		{
			ResultUtils.LoadSecondPassResults(result, indexSystemQueryResult.DocSums, requestFields);
		}
		return result;
	}

	private static TResult GetExecuteQueryResult<TParameters, TResult>(IQueryTask task) where TParameters : AbstractQueryParameters where TResult : AbstractQueryResult
	{
		ExecuteQueryTask<TParameters, TResult> executeQueryTask = task as ExecuteQueryTask<TParameters, TResult>;
		if (executeQueryTask == null)
		{
			ULS.SendTraceTag(2401226u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Invalid type for query task: {0}.", new object[1] { executeQueryTask }));
			throw new InvalidOperationException("Cannot extract ExecuteQuery results from task: " + task);
		}
		TResult result = executeQueryTask.Result;
		if (result == null)
		{
			ULS.SendTraceTag(2401227u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query task {0} does not contain results", new object[1] { executeQueryTask }));
		}
		return result;
	}

	public void SecondPass(ExecuteQueryParameters parameters, QueryResult targetResult, ISecondPassDescription description, TimeSpan timeout, IRefinerManager refinerHandler, EventTimer timer, IIndexCellSelection selection, RequestLoadMap loadMap, bool allowPartialResults)
	{
		MergedDocSumResult docSums = GetDocSums((AbstractQueryParameters)(object)parameters, description, timeout, timer, selection, loadMap, allowPartialResults);
		if (description.MergeSequence.Count() > 0)
		{
			ResultUtils.LoadSecondPassResults(targetResult, docSums.MergedResult, ((AbstractQueryParameters)parameters).RequestFields);
		}
		if (description.AggregationSpecification != null)
		{
			ResultUtils.LoadRefiners(targetResult, refinerHandler, docSums.AggregationBlobs, ref timer);
		}
	}

	public void SecondPass(ExecuteQueryParameters parameters, IndexSystemQueryResult targetResult, ISecondPassDescription description, TimeSpan timeout, IRefinerManager refinerHandler, EventTimer timer, IIndexCellSelection selection, RequestLoadMap loadMap, bool allowPartialResults)
	{
		MergedDocSumResult docSums = GetDocSums((AbstractQueryParameters)(object)parameters, description, timeout, timer, selection, loadMap, allowPartialResults);
		if (docSums != null)
		{
			targetResult.DocSums = docSums.MergedResult;
		}
	}

	public QueryResult DescribeResults(DescribeResultsParameters parameters, ISecondPassDescription mergeDescription, TimeSpan timeout, EventTimer timer, IIndexCellSelection selection, RequestLoadMap loadMap)
	{
		MergedDocSumResult docSums = GetDocSums((AbstractQueryParameters)(object)parameters, mergeDescription, timeout, timer, selection, loadMap, allowPartialResults: false);
		return BuildDocSumResult(parameters, docSums.MergedResult);
	}

	internal static QueryResult BuildDocSumResult(DescribeResultsParameters parameters, IDocSums mergedResult)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		QueryResult val = new QueryResult();
		val.DocIds = parameters.DocumentIds.ToArray();
		QueryResult result = val;
		ResultUtils.LoadSecondPassResults(result, mergedResult, ((AbstractQueryParameters)parameters).RequestFields);
		return result;
	}

	private MergedDocSumResult GetDocSums(AbstractQueryParameters parameters, ISecondPassDescription mergeDescription, TimeSpan timeout, EventTimer timer, IIndexCellSelection selection, RequestLoadMap loadMap, bool allowPartialResults)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		QuerySession session = querySessions.CreateSession();
		session.ProcessingOperation = MarsLookupUtils.OperationType.DocSumRetrieval;
		session.LoadMap = loadMap;
		try
		{
			statistics.DocSumInitiated(parameters.CorrelationId, parameters.TenantId);
			foreach (Pair<IIndexCell, long> targetCell in mergeDescription.TargetCells)
			{
				CreateDescribeResultsTask(session, parameters, targetCell.First, mergeDescription.GetResultDocumentIds(targetCell.First), mergeDescription.CollapseValues, mergeDescription.AggregationSpecification, targetCell.Second, selection, null);
			}
			Func<IIndexCell, IQueryTask, IQueryTask> backupTask = delegate(IIndexCell cell, IQueryTask task)
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				if (!(task is DescribeResultsTask describeResultsTask))
				{
					throw new InvalidOperationException($"Task {task} not a DescribeResultsTask");
				}
				QueryExecutor queryExecutor = this;
				QuerySession session2 = session;
				AbstractQueryParameters parameters2 = parameters;
				IList<long> documentIds = describeResultsTask.RequestParameters.DocumentIds;
				IList<IList<DocSumCollapseValue>> collapseValues = mergeDescription.CollapseValues;
				string aggregationSpecification = mergeDescription.AggregationSpecification;
				GenerationId queryGeneration = ((AbstractQueryParameters)describeResultsTask.RequestParameters).QueryGeneration;
				return queryExecutor.CreateDescribeResultsTask(session2, parameters2, cell, documentIds, collapseValues, aggregationSpecification, ((GenerationId)(ref queryGeneration)).AsInt64(), selection, task);
			};
			session.Failover = (IQueryTask task) => RunFailover(task, backupTask, selection, parameters.CorrelationId, loadMap, dispatcher);
			session.AllowPartialResults = allowPartialResults;
			session.TaskDispatchStarted();
			dispatcher.DispatchQuerySession(session, loadMap);
			session.TaskDispatchCompleted();
			session.AwaitingTasksCompletion();
			if (session.AwaitCompletion(timeout))
			{
				session.TasksCompleted();
				session.ThrowExceptionsIfFailed();
				bool calculateCollapseCounts = mergeDescription.CollapseValues != null && mergeDescription.CollapseValues.Count > 0;
				MergedDocSumResult result = MergeDocSums(parameters, session, calculateCollapseCounts, mergeDescription.MergeSequence);
				TransferDocSumEventData(parameters.CorrelationId, session, timer);
				return result;
			}
			ULS.SendTraceTag(2401228u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("DocSum {0} timed out, task status is: {1}, timeout is: {2}.", new object[3]
			{
				parameters.CorrelationId,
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
			statistics.DocSumFinished(parameters.CorrelationId, parameters.TenantId);
			querySessions.CleanupSession(session, !flag);
		}
	}

	private void TransferDocSumEventData(Guid correlationId, QuerySession session, EventTimer timer)
	{
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		long num4 = 0L;
		foreach (IQueryTask task in session.Tasks)
		{
			DescribeResultsTask describeResultsTask = task as DescribeResultsTask;
			Verify.NotNull<DescribeResultsTask>(describeResultsTask);
			num += task.ExecutionQueueTime + ((AbstractQueryResult)describeResultsTask.Result).ReturnQueueTime + ((AbstractQueryResult)describeResultsTask.Result).ExecutionQueueTime;
			long val = task.IndexCellSpentTime - describeResultsTask.Result.DocSumTime - ((AbstractQueryResult)describeResultsTask.Result).ExecutionQueueTime;
			num2 = Math.Max(val, num2);
			num3 += describeResultsTask.Result.ByteSize;
			num4 = Math.Max(num4, describeResultsTask.Result.DocSumTime);
		}
		int num5 = Math.Max(1, session.TaskCount);
		long averageQueryTaskQueuingMilliseconds = num / num5;
		timer.AddEventData(session.TaskCount, averageQueryTaskQueuingMilliseconds, num2, 0L, num4, 0L, 0L, num3);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("ExecuteDocsums timings, task dispatch {0} ms, blocked waiting {1} ms, total bytes received: {2}, {3} tasks: ", session.TaskDispatchTime, session.TaskCompletionBlockTime, num3, session.TaskCount);
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.AppendFormat("ExecuteDocsums BW={0},TD={1},B={2},n={3}: ", session.TaskCompletionBlockTime, session.TaskDispatchTime, num3, session.TaskCount);
		foreach (DescribeResultsTask item in session.Tasks.Select((IQueryTask task) => task as DescribeResultsTask))
		{
			Verify.NotNull<DescribeResultsTask>(item);
			AppendTaskTimings<DescribeResultsParameters, DescribeResultsResults>(stringBuilder, (AbstractQueryTask<DescribeResultsParameters, DescribeResultsResults>)item, success: true, finePrint: true);
			AppendTaskTimings<DescribeResultsParameters, DescribeResultsResults>(stringBuilder2, (AbstractQueryTask<DescribeResultsParameters, DescribeResultsResults>)item, success: true, finePrint: false);
		}
		foreach (DescribeResultsTask item2 in session.FailedTasks.OfType<DescribeResultsTask>())
		{
			AppendTaskTimings<DescribeResultsParameters, DescribeResultsResults>(stringBuilder, (AbstractQueryTask<DescribeResultsParameters, DescribeResultsResults>)item2, success: false, finePrint: true);
			AppendTaskTimings<DescribeResultsParameters, DescribeResultsResults>(stringBuilder2, (AbstractQueryTask<DescribeResultsParameters, DescribeResultsResults>)item2, success: false, finePrint: false);
		}
		ULS.SendTraceTag(2401229u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format(stringBuilder.ToString(0, stringBuilder.Length - 1), new object[0]));
		ULS.SendTraceTag(4321351u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format(stringBuilder2.ToString(0, stringBuilder2.Length - 1), new object[0]));
	}

	private MergedDocSumResult MergeDocSums(AbstractQueryParameters parameters, QuerySession session, bool calculateCollapseCounts, IEnumerable<IIndexCell> mergeSequence)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		MergedDocSumResult mergedDocSumResult = new MergedDocSumResult();
		foreach (IQueryTask task in session.Tasks)
		{
			DescribeResultsResults describeResultsResult = GetDescribeResultsResult(task);
			mergedDocSumResult.AddAggregationBlob(describeResultsResult.AggregationData);
			IDocSums result = (IDocSums)((describeResultsResult.SerializedResult != null) ? ((object)Packer.UnpackDocSums(describeResultsResult.SerializedResult)) : ((object)new DocSums(Guid.Empty)));
			mergedDocSumResult.AddResult(task.IndexCell, result);
		}
		if (parameters.RequestFields != null && parameters.RequestFields.Count > 0)
		{
			mergedDocSumResult.Merge(mergeSequence, parameters.RequestFields, calculateCollapseCounts);
		}
		return mergedDocSumResult;
	}

	private DescribeResultsResults GetDescribeResultsResult(IQueryTask task)
	{
		if (!(task is DescribeResultsTask { Result: var result } describeResultsTask))
		{
			ULS.SendTraceTag(2401230u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Invalid type for describe result task: {0}.", new object[1] { task }));
			throw new InvalidOperationException("Cannot extract DescribeResults results from task: " + task);
		}
		if (result == null)
		{
			ULS.SendTraceTag(2401231u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query task {0} does not contain results", new object[1] { describeResultsTask }));
		}
		return result;
	}

	private DescribeResultsTask CreateDescribeResultsTask(QuerySession session, AbstractQueryParameters parameters, IIndexCell indexCell, IList<long> documentIds, IList<IList<DocSumCollapseValue>> collapseValues, string aggregationSpecification, long generationid, IIndexCellSelection selection, IQueryTask failoverSourceTask)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (!queryServices.HasLookupService(indexCell.NodeName))
		{
			IIndexCell failoverCell = selection.GetFailoverCell(indexCell);
			if (failoverCell != null)
			{
				ULS.SendTraceTag(2401232u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("No query service injected for {0}, switching to {1}", new object[2] { indexCell, failoverCell }));
				CreateDescribeResultsTask(session, parameters, failoverCell, documentIds, collapseValues, aggregationSpecification, generationid, selection, failoverSourceTask);
			}
		}
		DescribeResultsTask describeResultsTask = describeResultsTasks.Get();
		describeResultsTask.RegisterPool(describeResultsTasks);
		DescribeResultsParameters val = new DescribeResultsParameters(parameters);
		val.DocumentIds = documentIds;
		val.DocSumCollapseValueList = collapseValues;
		((AbstractQueryParameters)val).QueryGeneration = GenerationId.op_Implicit(generationid);
		DescribeResultsParameters parameters2 = val;
		describeResultsTask.SetAggregationSpecification(aggregationSpecification);
		TaskSetup(session, parameters.CorrelationId, describeResultsTask, parameters2, indexCell, "FSIndex", failoverSourceTask);
		return describeResultsTask;
	}

	public IList<byte[]> TermStatisticsLookup(TermStatisticsParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, EventTimer timer, RequestLoadMap loadMap)
	{
		bool flag = false;
		QuerySession querySession = querySessions.CreateSession();
		querySession.ProcessingOperation = MarsLookupUtils.OperationType.TermStatisticsRetrieval;
		querySession.LoadMap = loadMap;
		try
		{
			CreateTermStatisticsTasks(querySession, parameters, indexCells, null);
			dispatcher.DispatchQuerySession(querySession, loadMap);
			if (querySession.AwaitCompletion(timeout))
			{
				querySession.ThrowExceptionsIfFailed();
				return MergeTermStatistics(querySession);
			}
			throw new TimeoutException($"Term statistics timeout: {querySession}, timeout is: {timeout}");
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
			querySessions.CleanupSession(querySession, !flag);
		}
	}

	internal static IList<byte[]> MergeTermStatistics(QuerySession session)
	{
		return (from TermStatisticsTask task in session.Tasks
			select task.Result.SerializedStatistics).ToList();
	}

	private void CreateTermStatisticsTasks(QuerySession session, TermStatisticsParameters parameters, IIndexCellSelection indexCells, IQueryTask failoverSourceTask)
	{
		IList<IIndexCell> list = (parameters.QueryAllFragments ? indexCells.Cells : ((!indexCells.Cells.Any()) ? new List<IIndexCell>() : indexCells.Cells.Where((IIndexCell c) => c.Fragment == indexCells.Cells.First().Fragment).ToList()));
		foreach (IndexCell item in list)
		{
			TaskSetup(session, ((AbstractQueryParameters)parameters).CorrelationId, new TermStatisticsTask(), parameters, item, "FSIndex", failoverSourceTask);
		}
	}

	public TermFrequencies TermFrequencyLookup(DictionaryFrequencyParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, EventTimer timer, RequestLoadMap loadMap)
	{
		return DoFrequencyLookup(parameters, indexCells, timeout, loadMap, BuildDictionaryFrequencyResult);
	}

	public DictionaryFrequencyResult DictionaryFrequencyLookup(DictionaryFrequencyParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, EventTimer timer, RequestLoadMap loadMap)
	{
		return DoFrequencyLookup(parameters, indexCells, timeout, loadMap, MergeDictionaryFrequencyResult);
	}

	private T DoFrequencyLookup<T>(DictionaryFrequencyParameters parameters, IIndexCellSelection indexCells, TimeSpan timeout, RequestLoadMap loadMap, Func<QuerySession, T> mergeResult) where T : class
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		QuerySession querySession = querySessions.CreateSession();
		querySession.ProcessingOperation = MarsLookupUtils.OperationType.TermFrequencyRetrieval;
		querySession.LoadMap = loadMap;
		try
		{
			statistics.TermFrequencyInitiated(Guid.Empty, parameters.TenantId);
			SupportedProducts? productName = EnvironmentUtils.GetProductName();
			if ((int)productName.GetValueOrDefault() == 0 && productName.HasValue)
			{
				ULS.SendTraceTag(17877212u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "TermFrequencyFanout : Fan-out active to all fragments.");
				foreach (IIndexCell cell in indexCells.Cells)
				{
					ULS.SendTraceTag(17877213u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Creating TermFrequency Task : Fanout-Active, Fragment-{0}, Cell-{1}.", new object[2] { cell.Fragment, cell.Name }));
					CreateDictionaryFrequencyLookupTask(querySession, parameters, cell, null);
				}
			}
			else
			{
				foreach (IIndexCell item in indexCells.Cells.Where((IIndexCell c) => c.Fragment == indexCells.Cells.First().Fragment))
				{
					ULS.SendTraceTag(17336395u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Creating TermFrequency Task : Fragment-{0}, Cell-{1}", new object[2] { item.Fragment, item.Name }));
					CreateDictionaryFrequencyLookupTask(querySession, parameters, item, null);
				}
			}
			dispatcher.DispatchQuerySession(querySession, loadMap);
			if (querySession.AwaitCompletion(timeout))
			{
				querySession.ThrowExceptionsIfFailed();
				return mergeResult(querySession);
			}
			throw new TimeoutException($"Term frequency timeout: {querySession}, timeout is: {timeout}");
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
			querySessions.CleanupSession(querySession, !flag);
		}
	}

	private TermFrequencies BuildDictionaryFrequencyResult(QuerySession session)
	{
		DictionaryFrequencyResult dictionaryFrequencyResult = MergeDictionaryFrequencyResult(session);
		return BuildTermFrequenciesResult(dictionaryFrequencyResult);
	}

	internal static DictionaryFrequencyResult MergeDictionaryFrequencyResult(QuerySession session)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Expected O, but got Unknown
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Expected O, but got Unknown
		SupportedProducts? productName = EnvironmentUtils.GetProductName();
		if ((int)productName.GetValueOrDefault() == 0 && productName.HasValue)
		{
			string text = string.Empty;
			bool flag = false;
			Stopwatch stopwatch = new Stopwatch();
			Stopwatch stopwatch2 = new Stopwatch();
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			long num = 0L;
			long num2 = 0L;
			stopwatch.Start();
			List<Tuple<IQueryTask, ITermFrequencyResult>> list = new List<Tuple<IQueryTask, ITermFrequencyResult>>();
			ULS.SendTraceTag(17877214u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "TermFrequencyFanout : Merging from all tasks.");
			long num3 = 0L;
			foreach (IQueryTask task in session.Tasks)
			{
				if (!(task is DictionaryFrequencyQueryTask dictionaryFrequencyQueryTask))
				{
					ULS.SendTraceTag(17877215u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Invalid task type {0} sent to dictionary frequency result processing. Aborting.", new object[1] { task }));
					return null;
				}
				stringBuilder.AppendFormat("[req:{0},is:{1},cn:{2},ics:{3},icsp:{4},dft:{5},s:{6}]", task.QueryRequestId, (task.IndexCell != null) ? task.IndexCell.IndexSystemName : string.Empty, (task.IndexCell != null) ? task.IndexCell.Name : string.Empty, (task.IndexCell != null) ? task.IndexCellSendTime.ToString() : string.Empty, task.IndexCellSpentTime, (dictionaryFrequencyQueryTask.Result != null) ? dictionaryFrequencyQueryTask.Result.DictionaryFrequencyTime.ToString() : string.Empty, (dictionaryFrequencyQueryTask.Result != null) ? ((AbstractQueryResult)dictionaryFrequencyQueryTask.Result).SizeEstimate.ToString() : string.Empty);
				if (dictionaryFrequencyQueryTask.Result == null || dictionaryFrequencyQueryTask.Result.SerializedDictionaryData == null)
				{
					ULS.SendTraceTag(17877216u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Task {0} has null results.", new object[1] { dictionaryFrequencyQueryTask }));
					continue;
				}
				stopwatch2.Start();
				ITermFrequencyResult val = Packer.UnpackTermFrequencyResult(dictionaryFrequencyQueryTask.Result.SerializedDictionaryData);
				stopwatch2.Stop();
				num += stopwatch2.ElapsedMilliseconds;
				stopwatch2.Reset();
				stringBuilder2.AppendFormat("[req:{0},tc:{1}]", ((AbstractQueryResult)dictionaryFrequencyQueryTask.Result).QueryRequestId, val.Terms.Count);
				if (num3 < dictionaryFrequencyQueryTask.Result.DictionaryFrequencyTime)
				{
					num3 = dictionaryFrequencyQueryTask.Result.DictionaryFrequencyTime;
				}
				if (val.Terms.Count > 0)
				{
					string text2 = val.Terms.Last();
					if (val.Terms.Count >= 1000 && (string.IsNullOrWhiteSpace(text) || string.CompareOrdinal(text2, text) < 0))
					{
						text = text2;
						flag = true;
					}
				}
				list.Add(new Tuple<IQueryTask, ITermFrequencyResult>(dictionaryFrequencyQueryTask, val));
			}
			SortedDictionary<string, long> sortedDictionary = new SortedDictionary<string, long>(StringComparer.Ordinal);
			foreach (Tuple<IQueryTask, ITermFrequencyResult> item3 in list)
			{
				IQueryTask item = item3.Item1;
				ITermFrequencyResult item2 = item3.Item2;
				stopwatch2.Start();
				for (int i = 0; i < item2.Terms.Count; i++)
				{
					string text3 = item2.Terms[i];
					long num4 = item2.Frequencies[i];
					if (flag && string.CompareOrdinal(text3, text) > 0)
					{
						ULS.SendTraceTag(17877217u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Task {0}, Low watermark hit. Setting Page Marker. At - {1}, Dropped - {2}.", new object[3]
						{
							item.Request.QueryRequestId,
							i,
							item2.Terms.Count - i
						}));
						break;
					}
					if (sortedDictionary.ContainsKey(text3))
					{
						sortedDictionary[text3] += num4;
					}
					else
					{
						sortedDictionary.Add(text3, num4);
					}
				}
				stopwatch2.Stop();
				num2 += stopwatch2.ElapsedMilliseconds;
				stopwatch2.Reset();
			}
			stopwatch2.Start();
			TermFrequencyResult val2 = new TermFrequencyResult((IList<string>)sortedDictionary.Keys.ToList(), (IList<long>)sortedDictionary.Values.ToList());
			byte[] serializedDictionaryData = Packer.Pack((ICheetahMessage)(object)val2);
			stopwatch2.Stop();
			num += stopwatch2.ElapsedMilliseconds;
			stopwatch2.Reset();
			stringBuilder2.AppendFormat("[req:{0},tc:{1}]", "Merged", val2.Terms.Count);
			DictionaryFrequencyResult val3 = new DictionaryFrequencyResult();
			val3.SerializedDictionaryData = serializedDictionaryData;
			val3.DictionaryFrequencyTime = num3;
			DictionaryFrequencyResult result = val3;
			stopwatch.Stop();
			ULS.SendTraceTag(17877218u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("MergeDictionaryFrequencyResult : Task Timings : {0}", new object[1] { stringBuilder.ToString() }));
			ULS.SendTraceTag(17877219u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("MergeDictionaryFrequencyResult : Completed in {0}ms. Serialize time : {1}ms, Merge time : {2}ms. Frequency Results Statistics : {3}", new object[4]
			{
				stopwatch.ElapsedMilliseconds,
				num,
				num2,
				stringBuilder2.ToString()
			}));
			return result;
		}
		if (!(session.Tasks.First() is DictionaryFrequencyQueryTask dictionaryFrequencyQueryTask2))
		{
			ULS.SendTraceTag(2401233u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Invalid task type {0} sent to dictionary frequency result processing.", new object[1] { session.Tasks.First() }));
			return null;
		}
		return dictionaryFrequencyQueryTask2.Result;
	}

	internal static TermFrequencies BuildTermFrequenciesResult(DictionaryFrequencyResult dictionaryFrequencyResult)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (dictionaryFrequencyResult != null && dictionaryFrequencyResult.SerializedDictionaryData != null)
		{
			ITermFrequencyResult val = Packer.UnpackTermFrequencyResult(dictionaryFrequencyResult.SerializedDictionaryData);
			return new TermFrequencies(val.Terms, val.Frequencies);
		}
		return new TermFrequencies();
	}

	private void CreateDictionaryFrequencyLookupTask(QuerySession session, DictionaryFrequencyParameters parameters, IIndexCell indexCell, IQueryTask failoverSourceTask)
	{
		TaskSetup(session, ULS.CorrelationGetVisibleID(), new DictionaryFrequencyQueryTask(), parameters, indexCell, parameters.IndexName, failoverSourceTask);
	}

	private static string GetTimeoutInformation(QuerySession session)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (IQueryTask task in session.Tasks)
		{
			if (!task.IsFinished)
			{
				stringBuilder.AppendFormat("IndexCell: {0} is not finished, ", task.IndexCell);
			}
			else
			{
				stringBuilder.AppendFormat("IndexCell: {0} is finished (did fail: {1}), ", task.IndexCell, task.FailCause != null);
			}
		}
		return stringBuilder.ToString(0, stringBuilder.Length - 2);
	}

	private static void AppendTaskTimings<TParam, TResult>(StringBuilder builder, AbstractQueryTask<TParam, TResult> task, bool success, bool finePrint) where TParam : AbstractQueryParameters where TResult : AbstractQueryResult
	{
		string format;
		string format2;
		string format3;
		if (finePrint)
		{
			format = "{0} cell: {1} at {2}, ";
			format2 = "total task time: {0} ms, query push queue: {1} ms, send to index call duration: {2} ms, ";
			format3 = "total in transit: {0} ms, index node execute queue: {1} ms, lookup: {2} ms, docsum lookup: {3} ms, ";
		}
		else
		{
			format = "{0}{1},";
			format2 = "T={0},Q={1},S={2}";
			format3 = ",TT={0},IQ={1},QL={2},DL={3}";
		}
		builder.Append("(");
		if (task.IndexCell != null)
		{
			builder.AppendFormat(format, success ? "" : "FAILEDTASK,", task.IndexCell.Name, task.IndexCell.NodeName);
		}
		builder.AppendFormat(format2, task.IndexCellSpentTime, task.ExecutionQueueTime, task.IndexCellSendTime);
		if (task.Result != null)
		{
			if (task is ExecuteQueryTask<ExecuteQueryParameters, ExecuteQueryResult2> executeQueryTask)
			{
				builder.AppendFormat(format3, executeQueryTask.IndexCellSpentTime - executeQueryTask.Result.TotalIndexTime - ((AbstractQueryResult)executeQueryTask.Result).ExecutionQueueTime - ((AbstractQueryResult)executeQueryTask.Result).ReturnQueueTime, ((AbstractQueryResult)executeQueryTask.Result).ExecutionQueueTime, executeQueryTask.Result.IndexLookupTime, executeQueryTask.Result.DocSumTime);
			}
			else if (task is DescribeResultsTask describeResultsTask)
			{
				builder.AppendFormat(format3, describeResultsTask.IndexCellSpentTime - describeResultsTask.Result.DocSumTime - ((AbstractQueryResult)describeResultsTask.Result).ExecutionQueueTime - ((AbstractQueryResult)describeResultsTask.Result).ReturnQueueTime - describeResultsTask.Result.RefinersTime, ((AbstractQueryResult)describeResultsTask.Result).ExecutionQueueTime, describeResultsTask.Result.RefinersTime, describeResultsTask.Result.DocSumTime);
			}
			else if (task is ExecuteQueryTask<ExecuteGraphQueryParameters, ExecuteGraphQueryResult> executeQueryTask2)
			{
				builder.AppendFormat(format3, executeQueryTask2.IndexCellSpentTime - executeQueryTask2.Result.TotalIndexTime - ((AbstractQueryResult)executeQueryTask2.Result).ExecutionQueueTime - ((AbstractQueryResult)executeQueryTask2.Result).ReturnQueueTime, ((AbstractQueryResult)executeQueryTask2.Result).ExecutionQueueTime, executeQueryTask2.Result.IndexLookupTime, executeQueryTask2.Result.DocSumTime);
			}
		}
		builder.Append("),");
	}

	internal static bool HasFailover(IQueryTask task, IIndexCellSelection selection, RequestLoadMap loadMap, IndexNodeQueryServices queryServices)
	{
		if (task.IsPermanentFailure())
		{
			ULS.SendTraceTag(20797190u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, "Failure is permanent: {0}", new object[1] { task.FailCause });
			return false;
		}
		try
		{
			return selection.HasFailoverCell(task.IndexCell, queryServices, loadMap);
		}
		catch (ThreadAbortException)
		{
			return false;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(9196376u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, ex3, log.Format("Exception caught during cell failover check: {0}", new object[1] { ex3 }), new object[0]);
			return false;
		}
	}

	internal static bool RunFailover(IQueryTask task, Func<IIndexCell, IQueryTask, IQueryTask> createBackupTask, IIndexCellSelection selection, Guid correlationId, RequestLoadMap loadMap, QueryRequestDispatcher dispatcher)
	{
		if (task.IsPermanentFailure())
		{
			ULS.SendTraceTag(20797191u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, "Failure is permanent: {0}", new object[1] { task.FailCause });
			return false;
		}
		try
		{
			bool flag = false;
			if (correlationId != ULS.CorrelationGetVisibleID() && correlationId != Guid.Empty)
			{
				ULS.CorrelationStart(correlationId);
				flag = true;
			}
			IIndexCell failoverCell = selection.GetFailoverCell(task.IndexCell);
			if (failoverCell == null)
			{
				return false;
			}
			IQueryTask queryTask = createBackupTask(failoverCell, task);
			ULS.SendTraceTag(2401234u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query task {0} on cell {1} failed. Failing over to task {2} on cell {3}", new object[4]
			{
				task.QueryRequestId,
				task.IndexCell.Name,
				queryTask.QueryRequestId,
				failoverCell.Name
			}));
			if (flag)
			{
				ULS.CorrelationEnd();
			}
			dispatcher.DispatchQueryTask(queryTask, loadMap);
			return true;
		}
		catch (ThreadAbortException)
		{
			return false;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(9196377u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, ex3, log.Format("Exception caught during cell failover: {0}", new object[1] { ex3 }), new object[0]);
			return false;
		}
	}

	public static IList<byte[]> BuildTermStatisticsResult(IList<byte[]> isResult)
	{
		return isResult;
	}
}
