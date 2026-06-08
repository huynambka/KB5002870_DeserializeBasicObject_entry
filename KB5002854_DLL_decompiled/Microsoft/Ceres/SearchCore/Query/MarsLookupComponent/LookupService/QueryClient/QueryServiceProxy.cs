using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class QueryServiceProxy
{
	private const int FlushLimit = 2097152;

	private readonly LogContext log = new LogContext(typeof(QueryServiceProxy));

	private readonly IIndexNodeQueryService queryService;

	private readonly ConcurrentQueue<IQueryTask> taskQueue;

	private int queueCount;

	internal IIndexNodeQueryService QueryService => queryService;

	public QueryServiceProxy(IIndexNodeQueryService queryService)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		this.queryService = queryService;
		taskQueue = new ConcurrentQueue<IQueryTask>();
	}

	public void Run(IQueryTask task)
	{
		task.QueuedForExecution();
		taskQueue.Enqueue(task);
		if (Interlocked.Increment(ref queueCount) == 1)
		{
			ThreadPool.QueueUserWorkItem(ThreadPoolCallBack);
		}
	}

	private void ThreadPoolCallBack(object state)
	{
		List<IQueryTask> list = new List<IQueryTask>();
		try
		{
			long num = 0L;
			DecrementQueueCountIfNotEmpty();
			IQueryTask result;
			while (taskQueue.TryDequeue(out result))
			{
				list.Add(result);
				num += result.SizeEstimate;
				if (num > 2097152)
				{
					ULS.SendTraceTag(2446922u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Flushing task batch, due to: (Size: {0})", new object[1] { num }));
					DoBeginQueryTasks(list);
					list.Clear();
					num = 0L;
				}
				DecrementQueueCountIfNotEmpty();
			}
			if (list.Count > 0)
			{
				DoBeginQueryTasks(list);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception exception)
		{
			foreach (IQueryTask item in list)
			{
				QueryTaskFailed(item, exception);
			}
			ThreadPool.QueueUserWorkItem(ThreadPoolCallBack);
		}
	}

	private void DecrementQueueCountIfNotEmpty()
	{
		int num;
		int value;
		do
		{
			num = Thread.VolatileRead(ref queueCount);
			value = ((num > 0) ? (num - 1) : num);
		}
		while (num != Interlocked.CompareExchange(ref queueCount, value, num));
	}

	private static void QueryTaskFailed(IQueryTask task, Exception exception)
	{
		task.CallbackReceivedOrTaskFailed();
		task.Failed(Extensions.PreserveStackTrace(exception));
	}

	private void DoBeginQueryTasks(List<IQueryTask> tasks)
	{
		bool flag = false;
		try
		{
			flag = CorrelationStart(tasks[0].Request.CorrelationId);
			if (log.IsVerboseEnabled())
			{
				foreach (IQueryTask task in tasks)
				{
					ULS.SendTraceTag(2401235u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Beginning query id {0} on service id {1}", new object[2] { task.QueryRequestId, task.QueryServiceId }));
				}
			}
			foreach (IQueryTask task2 in tasks)
			{
				task2.SendToIndex();
			}
			queryService.BeginExecuteQuery(tasks.Select((IQueryTask t) => t.Request).ToList());
			foreach (IQueryTask task3 in tasks)
			{
				task3.SentToIndex();
			}
		}
		finally
		{
			if (flag)
			{
				CorrelationEnd();
				flag = false;
			}
		}
	}

	private bool CorrelationStart(Guid correlationIdToSet)
	{
		Guid guid = ULS.CorrelationGetVisibleID();
		if (guid == correlationIdToSet || correlationIdToSet == Guid.Empty)
		{
			ULS.SendTraceTag(1872784u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SPQuery, (ULSTraceLevel)100, "QueryServiceProxy::CorrelationStart Not starting a correlation as either the id for correlation is already set or its value is Guid.Empty ");
			return false;
		}
		ULS.CorrelationStart(correlationIdToSet);
		return true;
	}

	private void CorrelationEnd()
	{
		ULS.CorrelationEnd();
	}
}
