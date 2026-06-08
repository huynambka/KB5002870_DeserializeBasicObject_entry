using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.BackgroundTasks;

internal sealed class BackgroundTaskManager : IDisposable
{
	internal delegate TimeSpan PerformBackgroundTask();

	internal const int MaxShutdownJoinInSeconds = 20;

	internal static readonly TimeSpan OneSecond = new TimeSpan(0, 0, 1);

	private static readonly byte[] BttCorrelationMarker = new byte[8] { 0, 0, 0, 0, 80, 247, 176, 12 };

	private static CorrelationMaker s_correlationMaker = new CorrelationMaker(BttCorrelationMarker);

	private ManualResetEvent m_stopTasksEvent = new ManualResetEvent(initialState: false);

	private TaskThreadCollection m_dedicatedTaskThreads = new TaskThreadCollection();

	private TaskThread m_sharedTaskThread;

	private LockInfo m_lock = new LockInfo();

	internal static CorrelationMaker CorrelationMaker => s_correlationMaker;

	internal ManualResetEvent StopEvent => m_stopTasksEvent;

	internal TaskHealth Health
	{
		get
		{
			TaskHealth result = TaskHealth.Healthy;
			if (m_sharedTaskThread != null)
			{
				result = m_sharedTaskThread.Health;
			}
			return result;
		}
	}

	internal TaskThreadCollection DedicatedTaskThreads => m_dedicatedTaskThreads;

	private IEnumerable<TaskThread> AllTaskThreads
	{
		get
		{
			if (m_sharedTaskThread != null)
			{
				yield return m_sharedTaskThread;
			}
			TaskThread[] dedicatedThreads = DedicatedTaskThreads.ToArray();
			try
			{
				TaskThread[] array = dedicatedThreads;
				for (int i = 0; i < array.Length; i++)
				{
					yield return array[i];
				}
			}
			finally
			{
			}
		}
	}

	internal BackgroundTaskManager()
	{
	}

	public void Dispose()
	{
		if (m_stopTasksEvent != null)
		{
			((IDisposable)m_stopTasksEvent).Dispose();
			m_stopTasksEvent = null;
		}
	}

	internal static TaskHealth Max(TaskHealth h1, TaskHealth h2)
	{
		if (h1 > h2)
		{
			return h1;
		}
		return h2;
	}

	internal void Stop()
	{
		try
		{
			ULS.SendTraceTag(5276676u, UlsInformation.CalculationServer, ULSTraceLevel.High, "BackgroundTaskManager.Stop: Stopping all background tasks (waiting for tasks to finish)");
			m_stopTasksEvent.Set();
			DateTime dateTime = DateTime.UtcNow + TimeSpan.FromSeconds(20.0);
			foreach (TaskThread allTaskThread in AllTaskThreads)
			{
				ULS.SendTraceTag(5276677u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "BackgroundTaskManager.Stop: Joining with thread {0}...", allTaskThread.Name);
				int num = Math.Max(0, (int)(dateTime - DateTime.UtcNow).TotalMilliseconds);
				bool flag = num != 0 && allTaskThread.Join(num);
				ULS.SendTraceTag(5276679u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "BackgroundTaskManager.Stop: Joining complete with thread {0}...", allTaskThread.Name);
			}
			ULS.SendTraceTag(5276680u, UlsInformation.CalculationServer, ULSTraceLevel.High, "BackgroundTaskManager.Stop: Background tasks are stopped");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5276681u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "BackgroundTaskManager.Stop: Got exception {0}", ex);
			throw;
		}
	}

	internal void RegisterTask(string taskName, PerformBackgroundTask task)
	{
		RegisterTask(taskName, task, TaskModel.Shared);
	}

	internal void RegisterTask(string taskName, PerformBackgroundTask task, TaskModel model)
	{
		RegisterTask(taskName, new SimpleBackgroundTask(task), model);
	}

	internal void RegisterTask(string taskName, IBackgroundTask task, TaskModel model)
	{
		TaskThread taskThread = null;
		using (new ExcelServerLock(m_lock))
		{
			switch (model)
			{
			case TaskModel.Shared:
				if (m_sharedTaskThread == null)
				{
					m_sharedTaskThread = InitializeTaskThread(new ShortTaskThread("Shared Execution Thread"));
					m_sharedTaskThread.Start();
				}
				taskThread = m_sharedTaskThread;
				break;
			case TaskModel.Dedicated:
				taskThread = InitializeTaskThread(new TaskThread(taskName));
				DedicatedTaskThreads.Add(taskThread);
				taskThread.Start();
				break;
			default:
				throw new ArgumentOutOfRangeException("model", "Wrong enum value passed into the model.");
			}
		}
		taskThread.Add(taskName, task);
	}

	private TaskThread InitializeTaskThread(TaskThread taskThread)
	{
		taskThread.BackgroundTaskManager = this;
		return taskThread;
	}
}
