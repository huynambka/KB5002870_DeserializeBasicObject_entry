using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.AnalysisServices.Streaming.Diagnostics;
using Microsoft.AnalysisServices.Streaming.Internal;

namespace Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;

internal abstract class BaseTask : IDisposable
{
	protected readonly Guid taskId;

	private volatile TaskState taskState;

	private volatile TaskStopReason taskStopReason;

	private int disposedIfNonZero;

	private CancellationTokenSource taskCtxSource;

	private ConcurrentDictionary<TaskState, ManualResetEventSlim> stateTransitionEvents;

	private DateTime scheduledExecutionTime;

	private Server server;

	private IndexedGetter<TaskState, WaitHandle> waitHandleGetter;

	public IIndexedGetter<TaskState, WaitHandle> StateWaitHandles
	{
		get
		{
			if (Thread.VolatileRead(ref disposedIfNonZero) != 0)
			{
				throw new ObjectDisposedException("this");
			}
			return waitHandleGetter;
		}
	}

	public abstract ScheduleInsertionPolicy InsertionPolicy { get; }

	public DateTime ScheduledExecutionTime => scheduledExecutionTime;

	public Server Server => server;

	public event EventHandler<TaskStateChangedEventArgs> StateChanged;

	protected BaseTask(Server server, DateTime scheduledExecutionTime)
	{
		disposedIfNonZero = 0;
		stateTransitionEvents = new ConcurrentDictionary<TaskState, ManualResetEventSlim>(Scheduler.MaximumParallelism, 3);
		this.server = server;
		this.scheduledExecutionTime = scheduledExecutionTime;
		taskId = Guid.NewGuid();
		taskState = TaskState.None;
		taskStopReason = TaskStopReason.NotStopped;
		taskCtxSource = new CancellationTokenSource();
		waitHandleGetter = new IndexedGetter<TaskState, WaitHandle>(GetWaitHandle);
		ChangeState(TaskState.Unscheduled);
	}

	~BaseTask()
	{
		Dispose(disposing: false);
		GC.SuppressFinalize(this);
	}

	internal void Cancel()
	{
		taskCtxSource.Cancel();
	}

	internal void Schedule()
	{
		ChangeState(TaskState.Pending);
	}

	private WaitHandle GetWaitHandle(TaskState state)
	{
		if (state == TaskState.Unscheduled)
		{
			throw new ArgumentOutOfRangeException("state", "Cannot create wait handle for initial (Unscheduled) state.");
		}
		ManualResetEventSlim createdEvent = null;
		ManualResetEventSlim manualResetEventSlim = null;
		try
		{
			manualResetEventSlim = stateTransitionEvents.GetOrAdd(state, delegate
			{
				createdEvent = new ManualResetEventSlim();
				return createdEvent;
			});
		}
		finally
		{
			if (createdEvent != null && createdEvent != manualResetEventSlim)
			{
				createdEvent.Dispose();
				createdEvent = null;
			}
		}
		if (createdEvent != null && state <= taskState)
		{
			createdEvent.Set();
		}
		return manualResetEventSlim.WaitHandle;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposing || Interlocked.Exchange(ref disposedIfNonZero, 1) != 0)
		{
			return;
		}
		ConcurrentDictionary<TaskState, ManualResetEventSlim> concurrentDictionary = Interlocked.Exchange(ref stateTransitionEvents, null);
		foreach (ManualResetEventSlim value in concurrentDictionary.Values)
		{
			value.Dispose();
		}
		concurrentDictionary.Clear();
	}

	private void ChangeState(TaskState newState)
	{
		ChangeState(newState, TaskStopReason.NotStopped);
	}

	private void ChangeState(TaskState newState, TaskStopReason stopReason)
	{
		ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "SSPM task ({0}: {1}) on {2} state changed from {3}/{4} to {5}/{6}", GetType().Name, taskId, Server.Name, taskState, taskStopReason, newState, stopReason);
		taskStopReason = stopReason;
		taskState = newState;
		ConcurrentDictionary<TaskState, ManualResetEventSlim> concurrentDictionary = Interlocked.CompareExchange(ref stateTransitionEvents, null, null);
		foreach (KeyValuePair<TaskState, ManualResetEventSlim> item in concurrentDictionary)
		{
			if (item.Key <= newState)
			{
				item.Value.Set();
			}
		}
		OnStateChanged(new TaskStateChangedEventArgs(newState, stopReason));
	}

	private void OnStateChanged(TaskStateChangedEventArgs e)
	{
		Interlocked.CompareExchange(ref this.StateChanged, null, null)?.Invoke(this, e);
	}

	protected abstract void Run(CancellationToken ctx);

	internal void RunInternal(CancellationToken ctx)
	{
		try
		{
			ChangeState(TaskState.Running);
			using (ctx.Register(taskCtxSource.Cancel))
			{
				Run(taskCtxSource.Token);
			}
			ChangeState(TaskState.Stopped, TaskStopReason.Completed);
		}
		catch (OperationCanceledException)
		{
			ChangeState(TaskState.Stopped, TaskStopReason.Cancelled);
		}
		catch (Exception ex2)
		{
			ChangeState(TaskState.Stopped, TaskStopReason.Aborted);
			ServerPool.Diagnostics.LogMessage(TraceLevel.Monitorable, "SSPM scheduled task execution failed: {0}", ex2.ToString());
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} ({1}@{2}): {3} [{4}]", GetType().Name, Server.Name, ScheduledExecutionTime, taskState, taskId);
	}
}
