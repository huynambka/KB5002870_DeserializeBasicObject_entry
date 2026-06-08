using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AnalysisServices.Streaming.Diagnostics;
using Microsoft.AnalysisServices.Streaming.Internal;

namespace Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;

internal class Scheduler : IDisposable
{
	private class TaskStartParameters
	{
		public CancellationToken ctx;

		public BaseTask task;
	}

	private CancellationTokenSource ctxSource;

	private DisposalGuard disposalGuard;

	private AutoResetEvent scanSchedulesEvent;

	private TaskQueue pendingTaskQueue;

	private Queue<Task> runningTasks;

	private Thread workerThread;

	public static int MaximumParallelism
	{
		get
		{
			ThreadPool.GetMaxThreads(out var workerThreads, out var _);
			return workerThreads;
		}
	}

	public Scheduler()
	{
		ctxSource = new CancellationTokenSource();
		disposalGuard = new DisposalGuard(GuardedDispose);
		scanSchedulesEvent = new AutoResetEvent(initialState: false);
		pendingTaskQueue = new TaskQueue();
		runningTasks = new Queue<Task>();
		workerThread = new Thread(RunWorkerThread);
		workerThread.Name = "SSPM Task Scheduler";
	}

	private void CleanupTasks(bool blockOnUncompleted)
	{
		ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "Draining task queue ... ({0})", blockOnUncompleted ? "Blocking" : "Non-Blocking");
		while (runningTasks.Count != 0)
		{
			Task task = runningTasks.Peek();
			ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "Cleaning up task #{0} ({1}) ...", task.Id, task.Status);
			if (blockOnUncompleted || task.IsCompleted)
			{
				try
				{
					task.Wait();
				}
				catch (Exception ex)
				{
					if (!(ex is AggregateException ex2) || !ex2.InnerExceptions.Where((Exception ie) => !(ie is OperationCanceledException)).Any())
					{
						ServerPool.Diagnostics.LogMessage(TraceLevel.Medium, "SSPM Task Scheduler Exception: {0}", ex);
					}
				}
				task.Dispose();
				runningTasks.Dequeue();
				ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "Cleaning up task #{0}: Success.", task.Id);
				continue;
			}
			ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "Cleaning up task #{0}: Not completed; aborting.", task.Id);
			break;
		}
	}

	public void Dispose()
	{
		disposalGuard.Dispose();
	}

	private void GuardedDispose()
	{
		ctxSource.Cancel();
		workerThread.Join();
		CleanupTasks(blockOnUncompleted: true);
		ctxSource.Dispose();
		ctxSource = null;
		scanSchedulesEvent.Dispose();
		scanSchedulesEvent = null;
	}

	public void Schedule(BaseTask task)
	{
		Schedule(task, null);
	}

	public void Schedule(BaseTask task, CancellationToken? ctx)
	{
		IDisposable disposable;
		try
		{
			disposable = disposalGuard.EnsureNoDispose(ctx);
		}
		catch (OperationCanceledException)
		{
			return;
		}
		catch (ObjectDisposedException)
		{
			return;
		}
		using (disposable)
		{
			pendingTaskQueue.Enqueue(task, out var headModified);
			if (headModified)
			{
				scanSchedulesEvent.Set();
			}
		}
	}

	public void Start()
	{
		using (disposalGuard.EnsureNoDispose())
		{
			using (ExecutionContext.SuppressFlow())
			{
				workerThread.Start();
			}
		}
	}

	private void RunWorkerThread()
	{
		CancellationToken token = ctxSource.Token;
		WaitHandle[] waitHandles = new WaitHandle[2] { scanSchedulesEvent, token.WaitHandle };
		int num;
		do
		{
			DateTime utcNow = DateTime.UtcNow;
			DateTime? nextExecutionTime;
			using (disposalGuard.EnsureNoDispose())
			{
				ServerPool.Diagnostics.LogVerbose("SSPM Task Scheduler: Dequeuing pending tasks through {0}.", utcNow);
				IEnumerable<BaseTask> enumerable = pendingTaskQueue.DequeueThrough(utcNow, out nextExecutionTime);
				foreach (BaseTask item2 in enumerable)
				{
					TaskStartParameters taskStartParameters = new TaskStartParameters();
					taskStartParameters.ctx = token;
					taskStartParameters.task = item2;
					TaskStartParameters state = taskStartParameters;
					Task item;
					using (ExecutionContext.SuppressFlow())
					{
						item = Task.Factory.StartNew(delegate(object o)
						{
							((TaskStartParameters)o).task.RunInternal(((TaskStartParameters)o).ctx);
						}, state);
					}
					runningTasks.Enqueue(item);
				}
				CleanupTasks(blockOnUncompleted: false);
			}
			if (!nextExecutionTime.HasValue)
			{
				ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "Task Scheduler: Waiting indefinitely for next task.");
				num = WaitHandle.WaitAny(waitHandles);
			}
			else
			{
				TimeSpan timeSpan = nextExecutionTime.Value - utcNow;
				ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "Task Scheduler: Waiting {0} for next task (at {1}).", timeSpan, nextExecutionTime);
				num = WaitHandle.WaitAny(waitHandles, timeSpan);
			}
			switch (num)
			{
			case 0:
				ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "Tracker worker thread (#{0}) wake: Scan schedules.", Thread.CurrentThread.ManagedThreadId);
				break;
			case 1:
				ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "Tracker worker thread (#{0}) wake: Canceled.", Thread.CurrentThread.ManagedThreadId);
				break;
			case 258:
				ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "Tracker worker thread (#{0}) wake: Timeout.", Thread.CurrentThread.ManagedThreadId);
				break;
			default:
				ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "Tracker worker thread (#{0}) wake: Unknown reason.", Thread.CurrentThread.ManagedThreadId);
				break;
			}
		}
		while (num != 1);
	}

	public void UnscheduleTasksWhere(Predicate<BaseTask> condition)
	{
		pendingTaskQueue.RemoveWhere(condition);
	}
}
