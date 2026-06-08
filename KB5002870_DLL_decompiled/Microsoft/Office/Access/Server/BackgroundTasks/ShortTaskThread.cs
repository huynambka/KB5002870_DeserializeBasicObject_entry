using System;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.BackgroundTasks;

internal class ShortTaskThread : TaskThread
{
	internal static readonly TimeSpan MaxAllowedTaskTime = TimeSpan.FromSeconds(1.0);

	internal static readonly TimeSpan CriticalAllowedTaskTime = TimeSpan.FromMilliseconds(MaxAllowedTaskTime.TotalMilliseconds * 4.0);

	private TimeStamp m_lastTaskStart;

	private TaskSite m_currentTaskSiteForLogging;

	internal override TaskHealth Health
	{
		get
		{
			TaskHealth taskHealth = TaskHealth.Healthy;
			TimeSpan currentJobAge = CurrentJobAge;
			TaskSite currentSiteForLogging = CurrentSiteForLogging;
			if (currentJobAge >= CriticalAllowedTaskTime)
			{
				taskHealth = TaskHealth.Critical;
			}
			else if (currentJobAge >= MaxAllowedTaskTime)
			{
				taskHealth = TaskHealth.Suspected;
			}
			try
			{
				if (taskHealth > TaskHealth.Healthy && currentSiteForLogging != null)
				{
					ULS.SendTraceTag(5276684u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ShortTaskThread.Health: ShortTaskThread is unhealthy. Offending job is probably {0}. Has been running for {1}ms.", currentSiteForLogging.Name, currentJobAge.TotalMilliseconds);
				}
			}
			catch (Exception)
			{
			}
			if (taskHealth < TaskHealth.Critical)
			{
				int version = 0;
				TaskSite[] array = base.TaskSites.ToArray(ref version);
				TaskSite[] array2 = array;
				foreach (TaskSite taskSite in array2)
				{
					taskHealth = BackgroundTaskManager.Max(taskSite.Health, taskHealth);
					if (taskHealth == TaskHealth.Critical)
					{
						break;
					}
				}
			}
			return taskHealth;
		}
	}

	private TimeSpan CurrentJobAge
	{
		get
		{
			TimeSpan result = TimeSpan.Zero;
			TimeStamp lastTaskStart = m_lastTaskStart;
			if (lastTaskStart != null)
			{
				result = lastTaskStart.GetAge();
			}
			return result;
		}
	}

	private TaskSite CurrentSiteForLogging => m_currentTaskSiteForLogging;

	public ShortTaskThread(string name)
		: base(name)
	{
	}

	protected override TaskSite CreateTaskSite(IBackgroundTask task, string taskName)
	{
		return new ShortTaskSite(task, taskName);
	}

	protected override void BeforeTaskExecute(TaskSite site)
	{
		base.BeforeTaskExecute(site);
		m_lastTaskStart = new TimeStamp(stamp: true);
		m_currentTaskSiteForLogging = site;
	}

	protected override void AfterTaskExecute(TaskSite site, Exception taskError)
	{
		base.AfterTaskExecute(site, taskError);
		if (taskError == null)
		{
			ShortTaskSite shortTaskSite = (ShortTaskSite)site;
			TimeSpan age = m_lastTaskStart.GetAge();
			ULS.SendTraceTag(5276685u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ShortTaskThread.AfterTaskExecute: Task {0} took {1} to run.", shortTaskSite.Name, age);
			bool flag = age > MaxAllowedTaskTime;
			shortTaskSite.OvertimeCounter.Push(flag);
			if (flag)
			{
				ULS.SendTraceTag(5276686u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ShortTaskThread.AfterTaskExecute: Task {0} has taken {1} to execute, which is too long. It's current health level is:{2}", shortTaskSite.Name, age, shortTaskSite.Health);
			}
			m_currentTaskSiteForLogging = null;
			m_lastTaskStart = null;
		}
	}

	protected override void OnThreadStarted()
	{
		base.OnThreadStarted();
		ULS.SendTraceTag(5276687u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ShortTaskThread.OnThreadStarted: Setting ShortTask thread to be high-pri.");
		base.BackgroundThread.Priority = ThreadPriority.AboveNormal;
	}
}
