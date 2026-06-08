using System;
using System.Collections.Concurrent;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class QuerySessions : IQuerySessions
{
	private const int QuerySessionPoolSize = 10;

	private readonly LogContext log = new LogContext(typeof(QuerySessions));

	private readonly Guid clientId;

	private readonly ResourcePool<QuerySession> querySessionPool;

	private readonly ConcurrentDictionary<Guid, QueryServiceStatus> queryServices = new ConcurrentDictionary<Guid, QueryServiceStatus>();

	private readonly ConcurrentDictionary<Guid, IQueryTask> queryTasks = new ConcurrentDictionary<Guid, IQueryTask>();

	private readonly Func<Guid, QueryServiceStatus> queryServiceStatusFactory = (Guid serviceId) => new QueryServiceStatus(serviceId);

	internal QuerySessions()
		: this(Guid.NewGuid())
	{
	}

	public QuerySessions(Guid clientId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		this.clientId = clientId;
		querySessionPool = new ResourcePool<QuerySession>(10, () => new QuerySession(this), delegate(QuerySession session)
		{
			session.Clear();
		}, delegate(QuerySession session)
		{
			session.Clear();
		});
	}

	public QuerySession CreateSession()
	{
		return querySessionPool.Get();
	}

	public void AssignQueryRequestId(IQueryTask task)
	{
		task.RecreateQueryId();
		while (!queryTasks.TryAdd(task.QueryRequestId, task))
		{
			task.RecreateQueryId();
		}
		task.QueryClientId = clientId;
	}

	public void RegisterTaskWithService(IQueryTask task, Guid serviceId)
	{
		QueryServiceStatus orAdd = queryServices.GetOrAdd(serviceId, queryServiceStatusFactory);
		orAdd.Register(task);
	}

	public void QueryCompleted(IIndexNodeQueryResult result)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		IQueryTask queryTask = RemoveAndUnregisterTask(result.QueryRequestId, result.QueryServiceId);
		DateTime? dateTime = null;
		if (queryTask != null)
		{
			bool flag = false;
			try
			{
				flag = CorrelationStart(queryTask.Request.CorrelationId);
				if (log.IsVerboseExEnabled())
				{
					dateTime = DateTime.UtcNow;
				}
				queryTask.CallbackReceivedOrTaskFailed();
				ExecuteQueryResult val = (ExecuteQueryResult)(object)((result is ExecuteQueryResult) ? result : null);
				if (val != null)
				{
					ExecuteQueryRequest<ExecuteQueryParameters> val2 = new ExecuteQueryRequest<ExecuteQueryParameters>();
					result = (IIndexNodeQueryResult)new ExecuteQueryResult2(val, (IIndexNodeQueryRequest)(object)val2);
				}
				if (queryTask.Session != null && queryTask.Session.LoadMap != null)
				{
					queryTask.Session.LoadMap.RemoveTask(queryTask);
				}
				queryTask.Complete(result);
				if (log.IsVerboseExEnabled())
				{
					TimeSpan timeSpan = DateTime.UtcNow.Subtract(dateTime.Value);
					ULS.SendTraceTag(6066884u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, log.Format("Client used {0} ms to record that the following queries where completed {1}", new object[2]
					{
						timeSpan.TotalMilliseconds,
						string.Join("|", result.QueryRequestId)
					}));
				}
				return;
			}
			finally
			{
				if (flag)
				{
					CorrelationEnd();
				}
			}
		}
		ULS.SendTraceTag(2401242u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query completed callback for unknown query task: {0} from service: {1}", new object[2] { result.QueryRequestId, result.QueryServiceId }));
	}

	public void QueryFailed(IIndexNodeQueryRequest request, Exception exception)
	{
		IQueryTask queryTask = RemoveAndUnregisterTask(request.QueryRequestId, request.QueryServiceId);
		if (queryTask != null)
		{
			bool flag = false;
			try
			{
				flag = CorrelationStart(queryTask.Request.CorrelationId);
				queryTask.CallbackReceivedOrTaskFailed();
				if (exception is PermanentFailureException && queryTask.Session != null && queryTask.Session.LoadMap != null)
				{
					queryTask.Session.LoadMap.RemoveTask(queryTask);
				}
				queryTask.Failed(exception);
				return;
			}
			finally
			{
				if (flag)
				{
					CorrelationEnd();
				}
			}
		}
		ULS.SendTraceTag(2401243u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query failed callback for unknown query task: {0} from service: {1} error: {2}", new object[3] { request.QueryRequestId, request.QueryServiceId, exception }));
	}

	public void ServiceRetracted(Guid serviceId)
	{
		if (queryServices.TryRemove(serviceId, out var value))
		{
			value.ServiceRetracted();
		}
	}

	public void CleanupSession(QuerySession session, bool recycle)
	{
		session.DisposeTimer();
		session.DisposePartialResultsTimer();
		session.AllowPartialResults = false;
		foreach (IQueryTask allTask in session.AllTasks)
		{
			IQueryTask queryTask = RemoveAndUnregisterTask(allTask.QueryRequestId, allTask.QueryServiceId);
			if (queryTask != null && recycle)
			{
				allTask.Free();
			}
		}
		if (recycle)
		{
			querySessionPool.Return(session);
		}
	}

	private IQueryTask RemoveAndUnregisterTask(Guid queryId, Guid serviceId)
	{
		if (!queryTasks.TryRemove(queryId, out var value))
		{
			return null;
		}
		if (!queryServices.TryGetValue(serviceId, out var value2))
		{
			ULS.SendTraceTag(2401244u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query completed callback {0} from unknown service {1}", new object[2] { queryId, serviceId }));
		}
		else
		{
			value2.Unregister(value);
		}
		return value;
	}

	private bool CorrelationStart(Guid correlationIdToSet)
	{
		Guid guid = ULS.CorrelationGetVisibleID();
		if (guid == correlationIdToSet || correlationIdToSet == Guid.Empty)
		{
			ULS.SendTraceTag(2430034u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SPQuery, (ULSTraceLevel)100, "QuerySessions::CorrelationStart Not starting a correlation as either the id for correlation is already set or its value is Guid.Empty ");
			return false;
		}
		ULS.CorrelationStart(correlationIdToSet);
		return true;
	}

	private void CorrelationEnd()
	{
		ULS.CorrelationEnd();
	}

	internal int CurrentSessionPoolSize()
	{
		return querySessionPool.CurrentPoolSize();
	}
}
