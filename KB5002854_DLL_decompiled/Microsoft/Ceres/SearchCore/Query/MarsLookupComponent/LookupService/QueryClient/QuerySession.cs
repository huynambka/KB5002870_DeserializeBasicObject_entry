using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.Common.Utils.LogFront.Uls;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class QuerySession : IQuerySession
{
	private sealed class TaskMutex
	{
	}

	private sealed class QuickFailoverTimerMutex
	{
	}

	private const long MinimumTaskFailoverWaitTime = 750L;

	private const long MinimumPartialResultWaitTime = 4000L;

	private const long MaximumPartialResultWaitTime = 14200L;

	private const long FailoverMultiplier = 3L;

	private const long PartialResultMultiplier = 5L;

	private static UlsLogFactory logFactory = new UlsLogFactory((IClock)null);

	private ILogFront log = logFactory.CreateLogger((LogCategory)0, "Query Session");

	private TaskMutex tMutex = new TaskMutex();

	private QuickFailoverTimerMutex quickFailoverTimerMutex = new QuickFailoverTimerMutex();

	private readonly IDictionary<Guid, IQueryTask> tasks = new Dictionary<Guid, IQueryTask>();

	private readonly IDictionary<Guid, IQueryTask> failedTasks = new Dictionary<Guid, IQueryTask>();

	private readonly IQuerySessions sessions;

	private int iteration = 50;

	private readonly CountdownEvent pendingRequestsCounter = new CountdownEvent(1);

	private int threadsAwaitingCompletion;

	private int abortWaiting;

	private Timer quickFailoverTimer;

	private bool quickFailoverTimerDisposed;

	private Timer partialResultTimer;

	private bool partialResultTimerDisposed;

	private readonly Dictionary<Guid, Guid> groupWinners = new Dictionary<Guid, Guid>();

	private long taskDispatchStartedTimeStamp;

	private long awaitingTasksCompletionTimeStamp;

	public int Iteration => iteration;

	public IEnumerable<IQueryTask> AllTasks
	{
		get
		{
			lock (tMutex)
			{
				return tasks.Values;
			}
		}
	}

	public RequestLoadMap LoadMap { get; set; }

	public bool AllowPartialResults { get; set; }

	public IEnumerable<IQueryTask> Tasks
	{
		get
		{
			lock (tMutex)
			{
				return tasks.Values;
			}
		}
	}

	public IEnumerable<IQueryTask> FailedTasks
	{
		get
		{
			lock (tMutex)
			{
				return failedTasks.Values;
			}
		}
	}

	public bool IsFailed
	{
		get
		{
			lock (tMutex)
			{
				foreach (IQueryTask value in tasks.Values)
				{
					if (value.IsFailed)
					{
						return true;
					}
				}
				return false;
			}
		}
	}

	public bool IsPartial { get; private set; }

	public bool NeedsMerge
	{
		get
		{
			lock (tMutex)
			{
				return tasks.Values.Count() > 1;
			}
		}
	}

	public Predicate<IQueryTask> Failover { get; set; }

	public Predicate<IQueryTask> HasFailover { get; set; }

	public long SizeSkew { get; set; }

	public long TaskDispatchTime { get; private set; }

	public long TaskCompletionBlockTime { get; private set; }

	public int TaskCount => Tasks.Count();

	public MarsLookupUtils.OperationType ProcessingOperation { get; set; }

	public QuerySession(IQuerySessions sessions)
	{
		this.sessions = sessions;
		LoadMap = null;
		SizeSkew = 1L;
	}

	public Guid? TrySetWinner(Guid groupId, IQueryTask task)
	{
		lock (tMutex)
		{
			if (task.SessionIteration != Iteration)
			{
				return null;
			}
			if (!groupWinners.ContainsKey(groupId))
			{
				groupWinners.Add(groupId, task.QueryRequestId);
			}
		}
		return groupWinners[groupId];
	}

	private IEnumerable<IQueryTask> GetCopyOfAllTasks()
	{
		lock (tMutex)
		{
			return new List<IQueryTask>(tasks.Values);
		}
	}

	public void AssignQueryTask(IQueryTask task)
	{
		sessions.AssignQueryRequestId(task);
		sessions.RegisterTaskWithService(task, task.QueryServiceId);
		AddTask(task);
	}

	private void AddTask(IQueryTask task)
	{
		if (task.Session != null)
		{
			throw new InvalidOperationException("QueryTask already have an owner.");
		}
		task.Session = this;
		lock (tMutex)
		{
			if (!task.SessionIteration.HasValue)
			{
				task.SessionIteration = Iteration;
			}
			if (task.SessionIteration != Iteration)
			{
				ULS.SendTraceTag(7439814u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Ignoring task {0} because it had an outdated session iteration", new object[1] { task.QueryRequestId });
			}
			else if (pendingRequestsCounter.TryAddCount())
			{
				tasks.Add(task.QueryRequestId, task);
			}
			else
			{
				ULS.SendTraceTag(17438406u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Session has already terminated, skipping addition of task");
			}
		}
	}

	public void IssuingRequest(IQueryTask task)
	{
		if (task.Session != this)
		{
			throw new InvalidOperationException($"Cannot issue task {task.QueryRequestId} owned by another session {task.Session}");
		}
	}

	public void AllRequestsIssued()
	{
		CompletedSignal(pendingRequestsCounter);
	}

	internal void FailoverNonCompletedTasks(object state)
	{
		bool flag = false;
		try
		{
			List<IQueryTask> source = GetCopyOfAllTasks().ToList();
			object[] array = (object[])state;
			_ = (long)array[0];
			Guid guid = (Guid)array[1];
			int num = (int)array[2];
			lock (tMutex)
			{
				if (num != Iteration)
				{
					((ILevelMessageLogger)log.TraceTag(18952353u, "FailoverNonCompletedTasks", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Query\\MarsLookupComponent\\LookupService\\QueryClient\\QuerySession.cs", 294)).Medium("Skipping failover on reused session", new object[0]);
					return;
				}
			}
			List<IQueryTask> list = new List<IQueryTask>();
			if (guid != ULS.CorrelationGetVisibleID() && guid != Guid.Empty)
			{
				ULS.CorrelationStart(guid);
				flag = true;
			}
			list.AddRange(source.Where((IQueryTask task) => !task.IsFinished && !task.IsFailed && HasFailover != null && Failover != null && HasFailover(task)));
			if (list.Count > 0)
			{
				foreach (IQueryTask item in list)
				{
					Failover(item);
				}
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("No failover required. ");
			List<IQueryTask> list2 = source.Where((IQueryTask task) => task.IsFailed).ToList();
			if (list2.Count > 0)
			{
				stringBuilder.Append("Already failed tasks: ");
				foreach (IQueryTask item2 in list2)
				{
					stringBuilder.Append(" {");
					stringBuilder.Append(item2.QueryRequestId);
					stringBuilder.Append(" on cell ");
					string value = ((item2.IndexCell != null) ? (item2.IndexCell.Name ?? "<null>") : "<null>");
					stringBuilder.Append(value);
					stringBuilder.Append("}");
				}
			}
			else
			{
				stringBuilder.Append("No failed tasks.");
			}
			((ILevelMessageLogger)log.TraceTag(3729239u, "FailoverNonCompletedTasks", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Query\\MarsLookupComponent\\LookupService\\QueryClient\\QuerySession.cs", 346)).Medium(stringBuilder.ToString(), new object[0]);
		}
		catch (Exception ex)
		{
			((ILevelMessageLogger)log.TraceTag(18952384u, "FailoverNonCompletedTasks", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Query\\MarsLookupComponent\\LookupService\\QueryClient\\QuerySession.cs", 352)).Medium("Uncaught exception during failover: {0}", new object[1] { ex });
		}
		finally
		{
			if (flag)
			{
				ULS.CorrelationEnd();
			}
		}
	}

	public void PartialResultsForTimedOutTasks(object state)
	{
		bool flag = false;
		try
		{
			object[] array = (object[])state;
			int num = (int)array[2];
			lock (tMutex)
			{
				if (num != Iteration)
				{
					((ILevelMessageLogger)log.TraceTag(19175361u, "PartialResultsForTimedOutTasks", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Query\\MarsLookupComponent\\LookupService\\QueryClient\\QuerySession.cs", 379)).Medium("Skipping partial result task completion on reused session", new object[0]);
					return;
				}
			}
			List<IQueryTask> list = new List<IQueryTask>();
			List<IQueryTask> source = GetCopyOfAllTasks().ToList();
			Guid guid = (Guid)array[1];
			if (guid != ULS.CorrelationGetVisibleID() && guid != Guid.Empty)
			{
				ULS.CorrelationStart(guid);
				flag = true;
			}
			list.AddRange(source.Where((IQueryTask task) => !task.IsFinished && !task.IsFailed));
			if (list.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("PartialResultsForTimedOutTasks, number of task to be set failed:" + list.Count);
				foreach (IQueryTask item in list)
				{
					item.Failed(new PartialResultTimeoutException("Partial result timer ended task on index cell"));
					stringBuilder.Append(" {");
					stringBuilder.Append(item.QueryRequestId);
					stringBuilder.Append(" on cell ");
					string value = ((item.IndexCell != null) ? (item.IndexCell.Name ?? "<null>") : "<null>");
					stringBuilder.Append(value);
					stringBuilder.Append("}");
					stringBuilder.Append(" Node set failed");
				}
				((ILevelMessageLogger)log.TraceTag(19175363u, "PartialResultsForTimedOutTasks", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Query\\MarsLookupComponent\\LookupService\\QueryClient\\QuerySession.cs", 418)).Medium(stringBuilder.ToString(), new object[0]);
			}
			IsPartial = true;
			while (!pendingRequestsCounter.IsSet)
			{
				CompletedSignal(pendingRequestsCounter);
			}
		}
		catch (Exception ex)
		{
			((ILevelMessageLogger)log.TraceTag(19175365u, "PartialResultsForTimedOutTasks", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Query\\MarsLookupComponent\\LookupService\\QueryClient\\QuerySession.cs", 432)).Medium("Uncaught exception during partial result timer: {0}", new object[1] { ex });
		}
		finally
		{
			if (flag)
			{
				ULS.CorrelationEnd();
			}
		}
	}

	internal void DisposeTimer()
	{
		lock (quickFailoverTimerMutex)
		{
			if (quickFailoverTimer != null)
			{
				quickFailoverTimer.Dispose();
				quickFailoverTimer = null;
				quickFailoverTimerDisposed = true;
			}
		}
	}

	internal void DisposePartialResultsTimer()
	{
		lock (quickFailoverTimerMutex)
		{
			if (partialResultTimer != null)
			{
				partialResultTimer.Dispose();
				partialResultTimer = null;
				partialResultTimerDisposed = true;
			}
		}
	}

	public void RequestCompleted(IQueryTask task)
	{
		if (task.Session != this)
		{
			throw new InvalidOperationException($"Cannot complete task {task.QueryRequestId} owned by another session {task.Session}");
		}
		lock (tMutex)
		{
			if (task.SessionIteration != Iteration)
			{
				return;
			}
		}
		if (task.IsFailed && (groupWinners.ContainsKey(task.GroupId) || (Failover != null && Failover(task))))
		{
			lock (tMutex)
			{
				failedTasks.Add(task.QueryRequestId, task);
				tasks.Remove(task.QueryRequestId);
			}
		}
		if (!task.IsFailed)
		{
			IEnumerable<IQueryTask> enumerable = from t in GetCopyOfAllTasks()
				where t != task && t.GroupId == task.GroupId
				select t;
			foreach (IQueryTask item in enumerable)
			{
				item.CallbackReceivedOrTaskFailed();
				item.Failed(new PreemptionException($"Task {item.QueryRequestId} of session {item.Session} was preempted by another competing task {task.QueryRequestId}."));
			}
		}
		lock (quickFailoverTimerMutex)
		{
			bool flag = quickFailoverTimer == null && !quickFailoverTimerDisposed && Failover != null;
			bool flag2 = partialResultTimer == null && !partialResultTimerDisposed && !task.IsFailed;
			if (flag || flag2)
			{
				int num;
				lock (tMutex)
				{
					num = Iteration;
				}
				long failoverSkew = GetFailoverSkew(task);
				if (flag)
				{
					long num2 = Math.Max(Math.Min(3 * (task.IndexCellSpentTime + task.ExecutionQueueTime) * failoverSkew, 1073741824L), 750L);
					ULS.SendTraceTag(3729240u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Failover timer starting with due time {0}ms.", new object[1] { num2 });
					quickFailoverTimer = new Timer(FailoverNonCompletedTasks, new object[3] { num2, task.CorrelationId, num }, num2, -1L);
				}
				if (flag2 && AllowPartialResults)
				{
					long num3 = 14200L;
					ULS.SendTraceTag(19175366u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Partial result timer starting with due time {0}ms.", new object[1] { num3 });
					partialResultTimer = new Timer(PartialResultsForTimedOutTasks, new object[3] { num3, task.CorrelationId, num }, num3, -1L);
				}
			}
		}
		lock (tMutex)
		{
			if (task.SessionIteration == Iteration)
			{
				CompletedSignal(pendingRequestsCounter);
			}
		}
	}

	private long GetFailoverSkew(IQueryTask task)
	{
		long num = SizeSkew;
		int num2 = 1;
		if (task != null && task.IndexCell != null && task.IndexCell.Fragment != null)
		{
			num2 = task.IndexCell.Fragment.RelativeSize;
		}
		if (num2 > 0)
		{
			num = Convert.ToInt64(Math.Ceiling((double)num / (double)num2));
		}
		return num;
	}

	private void CompletedSignal(CountdownEvent counter)
	{
		try
		{
			counter.Signal();
		}
		catch (InvalidOperationException ex)
		{
			if (Thread.VolatileRead(ref abortWaiting) < 1)
			{
				throw Extensions.PreserveStackTrace((Exception)ex);
			}
		}
	}

	public void TaskDispatchStarted()
	{
		taskDispatchStartedTimeStamp = TimingUtils.TimeStamp();
	}

	public void TaskDispatchCompleted()
	{
		TaskDispatchTime = TimingUtils.MillisecondsSince(taskDispatchStartedTimeStamp);
	}

	public void AwaitingTasksCompletion()
	{
		awaitingTasksCompletionTimeStamp = Stopwatch.GetTimestamp();
	}

	public void TasksCompleted()
	{
		TaskCompletionBlockTime = TimingUtils.MillisecondsSince(awaitingTasksCompletionTimeStamp);
	}

	public bool AwaitCompletion(TimeSpan timeout)
	{
		IEnumerable<IQueryTask> copyOfAllTasks = GetCopyOfAllTasks();
		if (copyOfAllTasks.Count() == 1 && timeout != TimeSpan.MaxValue)
		{
			lock (quickFailoverTimerMutex)
			{
				if (quickFailoverTimer == null && !quickFailoverTimerDisposed && Failover != null)
				{
					int num;
					lock (tMutex)
					{
						num = Iteration;
					}
					long val = (long)timeout.TotalMilliseconds / 3;
					val = Math.Max(val, 500L);
					val = Math.Min(val, 4294967292L);
					ULS.SendTraceTag(19947978u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Single-column failover timer starting with due time {0}ms.", new object[1] { val });
					quickFailoverTimer = new Timer(FailoverNonCompletedTasks, new object[3]
					{
						val,
						copyOfAllTasks.First().CorrelationId,
						num
					}, val, -1L);
				}
			}
		}
		return Await(pendingRequestsCounter, timeout);
	}

	private bool Await(CountdownEvent counter, TimeSpan timeout)
	{
		if (counter.IsSet)
		{
			return true;
		}
		try
		{
			Interlocked.Increment(ref threadsAwaitingCompletion);
			while (!counter.IsSet)
			{
				if (Thread.VolatileRead(ref abortWaiting) > 0)
				{
					return false;
				}
				int millisecondsTimeout = ((timeout.TotalMilliseconds > 2147483647.0) ? (-1) : ((int)timeout.TotalMilliseconds));
				if (!counter.Wait(millisecondsTimeout))
				{
					return false;
				}
			}
		}
		finally
		{
			Interlocked.Decrement(ref threadsAwaitingCompletion);
		}
		return true;
	}

	private void AbortWaitingClients()
	{
		try
		{
			Thread.VolatileWrite(ref abortWaiting, 1);
			if (Thread.VolatileRead(ref threadsAwaitingCompletion) > 0)
			{
				while (!pendingRequestsCounter.IsSet)
				{
					CompletedSignal(pendingRequestsCounter);
				}
			}
			while (Thread.VolatileRead(ref threadsAwaitingCompletion) > 0)
			{
				Thread.Sleep(200);
			}
		}
		finally
		{
			Thread.VolatileWrite(ref abortWaiting, 0);
		}
	}

	public void ThrowExceptionsIfFailed()
	{
		if (AllowPartialResults)
		{
			if (IsFailed && !IsPartial)
			{
				IsPartial = true;
			}
		}
		else if (IsFailed)
		{
			List<Exception> list = (from task in GetCopyOfAllTasks()
				where task.IsFailed
				select task.FailCause).ToList();
			if (list.Count > 0)
			{
				throw new AggregateException(list);
			}
		}
	}

	public void Clear()
	{
		lock (tMutex)
		{
			tasks.Clear();
			failedTasks.Clear();
			groupWinners.Clear();
			iteration = (iteration + 1) % 1000000;
		}
		AbortWaitingClients();
		pendingRequestsCounter.Reset(1);
		taskDispatchStartedTimeStamp = 0L;
		awaitingTasksCompletionTimeStamp = 0L;
		SizeSkew = 1L;
		TaskDispatchTime = 0L;
		TaskCompletionBlockTime = 0L;
		DisposeTimer();
		quickFailoverTimerDisposed = false;
		DisposePartialResultsTimer();
		partialResultTimerDisposed = false;
		LoadMap = null;
		IsPartial = false;
		AllowPartialResults = false;
	}
}
