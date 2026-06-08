using System;

namespace Microsoft.Office.Access.Services.BackgroundTasks;

internal class TaskSite : ITaskSite
{
	private IBackgroundTask m_task;

	private DateTime m_nextRun;

	private string m_name;

	public IBackgroundTask Task => m_task;

	public DateTime NextRun => m_nextRun;

	internal virtual TaskHealth Health => TaskHealth.Healthy;

	internal string Name => m_name;

	internal TaskSite(IBackgroundTask task, string name)
	{
		m_task = task;
		m_nextRun = DateTime.UtcNow;
		m_name = name;
		Task.SetSite(this);
	}

	public void SetNextExecutionTime(TimeSpan span)
	{
		m_nextRun = DateTime.Now.ToUniversalTime() + span;
	}

	public void SetNextExecutionTime(DateTime time)
	{
		m_nextRun = time.ToUniversalTime();
	}

	internal void Execute()
	{
		Task.Execute();
	}
}
