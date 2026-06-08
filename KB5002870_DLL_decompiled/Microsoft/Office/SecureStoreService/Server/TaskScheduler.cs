using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.SecureStoreService.Server;

internal class TaskScheduler
{
	public enum State
	{
		Initial,
		Starting,
		Running,
		Stopping,
		Stopped
	}

	public static readonly TimeSpan MaxWaitTime = TimeSpan.FromHours(24.0);

	public static readonly TimeSpan MinWaitTime = TimeSpan.FromMinutes(5.0);

	private ManualResetEvent stopEvent = new ManualResetEvent(initialState: false);

	private object lockObject = new object();

	private Thread workerThread;

	private State taskState;

	private List<ITask> tasks;

	public State Status
	{
		get
		{
			lock (lockObject)
			{
				return taskState;
			}
		}
	}

	public TaskScheduler(List<ITask> tasks)
	{
		this.tasks = tasks;
		taskState = State.Initial;
	}

	public void Start()
	{
		lock (lockObject)
		{
			if (taskState != State.Stopped && taskState != State.Initial)
			{
				ULS.SendTraceTag(1701605939u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "TaskScheduler is running. State =" + taskState);
				return;
			}
			workerThread = new Thread(DoWork);
			workerThread.IsBackground = true;
			workerThread.Name = "SSS_TaskScheduler";
			taskState = State.Starting;
			workerThread.Start();
		}
	}

	public void Stop()
	{
		stopEvent.Set();
	}

	private void DoWork()
	{
		lock (lockObject)
		{
			taskState = State.Running;
		}
		ULS.SendTraceTag(1701605940u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "TaskScheduler.DoWork - Enter");
		TimeSpan timeout = MinWaitTime;
		bool flag = false;
		while (!flag)
		{
			if (!stopEvent.WaitOne(timeout, exitContext: false))
			{
				ULS.SendTraceTag(1701605941u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "TaskScheduler.DoWork - Before Calling Execute");
				DateTime dateTime = DateTime.UtcNow + MaxWaitTime;
				for (int i = 0; i < tasks.Count; i++)
				{
					try
					{
						tasks[i].Execute();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1701605942u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "TaskScheduler.DoWork - Execute failed with exception:" + ex.ToString());
						throw;
					}
					if (dateTime > tasks[i].NextTaskRunTime)
					{
						dateTime = tasks[i].NextTaskRunTime;
					}
				}
				TimeSpan timeSpan = dateTime - DateTime.UtcNow;
				timeout = ((timeSpan < MinWaitTime) ? MinWaitTime : ((!(timeSpan > MaxWaitTime)) ? timeSpan : MaxWaitTime));
				ULS.SendTraceTag(1701605943u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "TaskScheduler.DoWork - After Calling Execute - Going to wait. Wait time (in minutes)= " + timeout.TotalMinutes);
			}
			else
			{
				ULS.SendTraceTag(1701605944u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "TaskScheduler.DoWork - Received stop signal");
				flag = true;
			}
		}
		ULS.SendTraceTag(1701605945u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "TaskScheduler.DoWork - Leave");
		lock (lockObject)
		{
			taskState = State.Stopped;
		}
	}
}
