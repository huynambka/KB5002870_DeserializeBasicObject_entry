using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

internal class DLPExpressLaneTaskManager : IDisposable
{
	private const string LogCategory = "DLPExpressLaneTaskManager";

	private readonly bool _cancelLongRunTasks;

	private readonly int _longRunTaskLifeTimeMsec;

	private readonly IClientLoggingService ULS;

	private bool _disposed;

	protected readonly Dictionary<Task, Tuple<CancellationTokenSource, long>> TaskCollection = new Dictionary<Task, Tuple<CancellationTokenSource, long>>();

	protected readonly ReaderWriterLock RwLock = new ReaderWriterLock();

	protected int AddTaskLockTimeoutMsec = 100;

	protected int MaintenanceLockTimeoutMsec = 500;

	protected int MaintenanceTimerIntervalMsec = 5000;

	protected Timer MaintenanceTimer;

	protected bool MaitenanceTimerIsRunning;

	internal DLPExpressLaneTaskManager(IClientLoggingService logging, bool cancelLongRunTasks, int longRunTaskLifeTimeMsec)
	{
		ULS = logging;
		_cancelLongRunTasks = cancelLongRunTasks;
		_longRunTaskLifeTimeMsec = longRunTaskLifeTimeMsec;
		MaintenanceTimer = new Timer(MaintenanceJob, null, -1, -1);
		MaitenanceTimerIsRunning = false;
	}

	internal bool AddTask(Task task, CancellationTokenSource tokenSource)
	{
		ULS.SendTraceTag(17642016u, "DLPExpressLaneTaskManager", TraceEventType.Verbose, "AddTask:: started");
		try
		{
			RwLock.AcquireWriterLock(AddTaskLockTimeoutMsec);
			try
			{
				if (!TaskCollection.ContainsKey(task))
				{
					TaskCollection[task] = Tuple.Create(tokenSource, DateTime.UtcNow.Ticks);
					ULS.SendTraceTag(17642017u, "DLPExpressLaneTaskManager", TraceEventType.Verbose, "Task {0} is added. Total count: {1}", task.Id, TaskCollection.Count);
					EnsureTimerInProperStatus();
					return true;
				}
				ULS.SendTraceTag(17642018u, "DLPExpressLaneTaskManager", TraceEventType.Warning, "Task {0} already existed", task.Id);
				return false;
			}
			finally
			{
				RwLock.ReleaseWriterLock();
			}
		}
		catch (ApplicationException innerException)
		{
			throw new DLPExpressLaneException(string.Format(CultureInfo.InvariantCulture, "DLPExpressLaneTaskManager::AddTask locking failed when adding task id {0}", new object[1] { task.Id }), innerException);
		}
	}

	public virtual void Dispose()
	{
		if (!_disposed)
		{
			ULS.SendTraceTag(17642019u, "DLPExpressLaneTaskManager", TraceEventType.Verbose, "Disposing...");
			MaintenanceTimer.Dispose();
			_disposed = true;
		}
	}

	private void MaintenanceJob(object state)
	{
		ULS.SendTraceTag(17642048u, "DLPExpressLaneTaskManager", TraceEventType.Verbose, "MaintenanceJob: started");
		try
		{
			RwLock.AcquireReaderLock(MaintenanceLockTimeoutMsec);
			try
			{
				List<Tuple<Task, CancellationTokenSource>> tasksToRemove = GetTasksToRemove();
				if (tasksToRemove.Count == 0)
				{
					ULS.SendTraceTag(17642049u, "DLPExpressLaneTaskManager", TraceEventType.Verbose, "MaintenanceJob: nothing to maintain");
					return;
				}
				try
				{
					LockCookie lockCookie = RwLock.UpgradeToWriterLock(MaintenanceLockTimeoutMsec);
					try
					{
						RemoveFinishedTask(tasksToRemove);
						EnsureTimerInProperStatus();
					}
					finally
					{
						RwLock.DowngradeFromWriterLock(ref lockCookie);
					}
				}
				catch (ApplicationException innerException)
				{
					throw new DLPExpressLaneException("DLPExpressLaneTaskManager::MaintenanceJob writer locking failed when doing maintenance", innerException);
				}
			}
			finally
			{
				RwLock.ReleaseReaderLock();
			}
		}
		catch (ApplicationException innerException2)
		{
			throw new DLPExpressLaneException("DLPExpressLaneTaskManager::MaintenanceJob reader locking failed when doing maintenance", innerException2);
		}
	}

	private List<Tuple<Task, CancellationTokenSource>> GetTasksToRemove()
	{
		List<Tuple<Task, CancellationTokenSource>> list = new List<Tuple<Task, CancellationTokenSource>>();
		if (!RwLock.IsReaderLockHeld)
		{
			throw new DLPExpressLaneException("DLPExpressLaneTaskManager::GetTasksToRemove upper stream should hold reader lock");
		}
		long ticks = DateTime.UtcNow.Ticks;
		foreach (KeyValuePair<Task, Tuple<CancellationTokenSource, long>> item3 in TaskCollection)
		{
			Task key = item3.Key;
			Tuple<CancellationTokenSource, long> value = item3.Value;
			CancellationTokenSource item = value.Item1;
			long item2 = value.Item2;
			if (key.IsCompleted || key.IsCanceled)
			{
				ULS.SendTraceTag(17642050u, "DLPExpressLaneTaskManager", TraceEventType.Verbose, "Task {0} has been {1}", key.Id, key.IsCompleted ? "completed" : "cancelled");
				list.Add(new Tuple<Task, CancellationTokenSource>(key, item));
			}
			else if (key.IsFaulted)
			{
				ULS.SendTraceTag(17642051u, "DLPExpressLaneTaskManager", TraceEventType.Information, "Task {0} stopped because of faults. Exception: {1}", key.Id, key.Exception);
				list.Add(new Tuple<Task, CancellationTokenSource>(key, item));
			}
			else if (_cancelLongRunTasks && _longRunTaskLifeTimeMsec > 0 && ticks - item2 > (long)_longRunTaskLifeTimeMsec * 10000L)
			{
				ULS.SendTraceTag(17642052u, "DLPExpressLaneTaskManager", TraceEventType.Information, "Task {0} has been added for more than {1} milliseconds and will be cancelled [Status: {2}]", key.Id, (ticks - item2) / 10000, key.Status);
				if (item != null)
				{
					item.Cancel();
					continue;
				}
				ULS.SendTraceTag(17949715u, "DLPExpressLaneTaskManager", TraceEventType.Information, "Task {0} cannot be cancelled because not cacellation token was supplied", key.Id);
			}
		}
		return list;
	}

	private void RemoveFinishedTask(List<Tuple<Task, CancellationTokenSource>> tasksToRemove)
	{
		if (!RwLock.IsWriterLockHeld)
		{
			throw new DLPExpressLaneException("DLPExpressLaneTaskManager::RemoveFinishedTask upper stream should hold writer lock");
		}
		int count = TaskCollection.Count;
		int num = 0;
		int num2 = 0;
		foreach (Tuple<Task, CancellationTokenSource> item3 in tasksToRemove)
		{
			Task item = item3.Item1;
			CancellationTokenSource item2 = item3.Item2;
			if (TaskCollection.Remove(item))
			{
				if (item.IsFaulted)
				{
					num2++;
				}
				else if (item.IsCanceled)
				{
					num++;
				}
				item2?.Dispose();
			}
		}
		int count2 = TaskCollection.Count;
		ULS.SendTraceTag(17642053u, "DLPExpressLaneTaskManager", TraceEventType.Information, "Task collection count before/after maintenance: {0}/{1}", count, count2);
		if (num > 0)
		{
			ULS.SendTraceTag(17642054u, "DLPExpressLaneTaskManager", TraceEventType.Warning, "{0} tasks were cancelled.", num);
		}
		if (num2 > 0)
		{
			ULS.SendTraceTag(17642055u, "DLPExpressLaneTaskManager", TraceEventType.Warning, "{0} tasks got exceptions.", num2);
		}
	}

	private void EnsureTimerInProperStatus()
	{
		if (!RwLock.IsWriterLockHeld)
		{
			throw new DLPExpressLaneException("DLPExpressLaneTaskManager::EnsureTimerInProperStatus upper stream should hold writer lock");
		}
		if (TaskCollection.Count == 0)
		{
			ULS.SendTraceTag(17642056u, "DLPExpressLaneTaskManager", TraceEventType.Information, "Stop maintenance timer");
			MaintenanceTimer.Change(-1, -1);
			MaitenanceTimerIsRunning = false;
		}
		else if (!MaitenanceTimerIsRunning)
		{
			if (MaintenanceTimerIntervalMsec < AddTaskLockTimeoutMsec || MaintenanceTimerIntervalMsec < MaintenanceLockTimeoutMsec)
			{
				throw new DLPExpressLaneInvalidArgumentException(string.Format(CultureInfo.InvariantCulture, "Maintenance timer interval {0} should be larger than the lock timeouts {1},{2}", new object[3] { MaintenanceTimerIntervalMsec, AddTaskLockTimeoutMsec, MaintenanceLockTimeoutMsec }));
			}
			ULS.SendTraceTag(17642057u, "DLPExpressLaneTaskManager", TraceEventType.Verbose, "Start maintenance timer [Interval:{0}]", MaintenanceTimerIntervalMsec);
			MaintenanceTimer.Change(0, MaintenanceTimerIntervalMsec);
			MaitenanceTimerIsRunning = true;
		}
	}
}
