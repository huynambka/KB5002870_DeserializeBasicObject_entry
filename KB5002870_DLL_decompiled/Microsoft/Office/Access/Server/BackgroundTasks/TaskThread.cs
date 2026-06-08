using System;
using System.Security.Principal;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.BackgroundTasks;

internal class TaskThread
{
	private const int BackgroundTaskManagerFailurePenaltySeconds = 20;

	private static readonly GenericPrincipal BttPrincipal = new GenericPrincipal(new GenericIdentity(""), null);

	private BackgroundTaskManager m_manager;

	private Thread m_backgroundThread;

	private TaskSiteCollection m_tasks = new TaskSiteCollection();

	private string m_name;

	internal BackgroundTaskManager BackgroundTaskManager
	{
		get
		{
			return m_manager;
		}
		set
		{
			m_manager = value;
		}
	}

	internal string Name => m_name;

	internal virtual TaskHealth Health => TaskHealth.Healthy;

	internal TaskSiteCollection TaskSites => m_tasks;

	protected Thread BackgroundThread => m_backgroundThread;

	internal TaskThread(string name)
	{
		m_backgroundThread = new Thread(ExecuteBackgroundTasks);
		m_backgroundThread.Name = "BTT:" + name;
		m_backgroundThread.IsBackground = true;
		m_name = name;
	}

	internal void Start()
	{
		using (new AutoPrincipalSwitcher(BttPrincipal))
		{
			m_backgroundThread.Start();
		}
		OnThreadStarted();
	}

	internal void Add(string taskName, IBackgroundTask task)
	{
		m_tasks.Add(CreateTaskSite(task, taskName));
	}

	internal bool Join(int timeout)
	{
		return m_backgroundThread.Join(timeout);
	}

	protected virtual TaskSite CreateTaskSite(IBackgroundTask task, string taskName)
	{
		return new TaskSite(task, taskName);
	}

	protected virtual void OnThreadStarted()
	{
	}

	protected virtual void BeforeTaskExecute(TaskSite site)
	{
	}

	protected virtual void AfterTaskExecute(TaskSite site, Exception taskError)
	{
	}

	private void ExecuteBackgroundTasks()
	{
		using (BackgroundTaskManager.CorrelationMaker.EnterCorrelationScope(m_backgroundThread.Name.GetHashCode()))
		{
			ULS.CorrelationAdd("Name", "BTT: " + Name);
			ULS.SendTraceTag(5276688u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "TaskThread.ExecuteBackgroundTasks: Thread executed.");
			TimeSpan timeSpan = TimeSpan.FromSeconds(0.1);
			try
			{
				bool flag = false;
				int num = 0;
				int version = m_tasks.Version;
				TaskSite[] array = null;
				while (!flag)
				{
					try
					{
						if (array == null || m_tasks.Version > version)
						{
							array = m_tasks.ToArray(ref version);
							num = 0;
						}
						if (array.Length == 0)
						{
							Thread.Sleep(1000);
							continue;
						}
						int num2 = num;
						DateTime nextRun = array[num2].NextRun;
						int num3 = num;
						do
						{
							if (array[num].NextRun < nextRun)
							{
								nextRun = array[num].NextRun;
								num2 = num;
							}
							num = (num + 1) % array.Length;
						}
						while (num != num3);
						num = num2;
						DateTime dateTime = DateTime.Now.ToUniversalTime();
						if (nextRun - timeSpan <= dateTime)
						{
							TaskSite taskSite = array[num];
							TimeSpan? timeSpan2 = null;
							try
							{
								BeforeTaskExecute(taskSite);
								Exception taskError = null;
								try
								{
									ULS.SendTraceTag(5276689u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "TaskThread.ExecuteBackgroundTasks: Starting task {0}", taskSite.Name);
									using (BackgroundTaskManager.CorrelationMaker.EnterCorrelationScope())
									{
										ULS.CorrelationAdd("Name", "Task: " + taskSite.Name);
										taskSite.Task.Execute();
									}
									ULS.SendTraceTag(5276690u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "TaskThread.ExecuteBackgroundTasks: Finished task {0}", taskSite.Name);
								}
								catch (Exception ex)
								{
									taskError = ex;
									throw;
								}
								finally
								{
									AfterTaskExecute(taskSite, taskError);
								}
							}
							catch (ThreadAbortException)
							{
								throw;
							}
							catch (Exception ex3)
							{
								if (ExceptionHelper.IsUnrecoverable(ex3))
								{
									throw;
								}
								ULS.SendTraceTag(5276691u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "TaskThread.ExecuteBackgroundTasks: Running task #{0} ({1}) failed. Setting tasks next run to be in {2} seconds. Error was: {3}", num, taskSite.Name, 20, ex3);
								timeSpan2 = TimeSpan.FromSeconds(20.0);
							}
							if (timeSpan2.HasValue)
							{
								taskSite.SetNextExecutionTime(timeSpan2.Value);
							}
							else
							{
								DateTime dateTime2 = DateTime.UtcNow + BackgroundTaskManager.OneSecond;
								if (dateTime2 > taskSite.NextRun)
								{
									taskSite.SetNextExecutionTime(dateTime2);
								}
							}
							flag = BackgroundTaskManager == null || BackgroundTaskManager.StopEvent == null || BackgroundTaskManager.StopEvent.WaitOne(0, exitContext: false);
						}
						else
						{
							TimeSpan timeout = nextRun - dateTime;
							flag = BackgroundTaskManager == null || BackgroundTaskManager.StopEvent == null || BackgroundTaskManager.StopEvent.WaitOne(timeout, exitContext: false);
						}
						num = (num + 1) % array.Length;
					}
					catch (ThreadAbortException)
					{
						throw;
					}
					catch (Exception ex5)
					{
						if (ExceptionHelper.IsUnrecoverable(ex5))
						{
							throw;
						}
						ULS.SendTraceTag(5276692u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "TaskThread.ExecuteBackgroundTasks: Inner loop had an error. Exception occurred - {0}", ex5);
					}
				}
			}
			catch (ThreadAbortException)
			{
				throw;
			}
			catch (Exception ex7)
			{
				if (ExceptionHelper.IsUnrecoverable(ex7))
				{
					throw;
				}
				ULS.SendTraceTag(5276693u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "TaskThread.ExecuteBackgroundTasks: Exception occurred - {0}", ex7);
			}
		}
	}
}
