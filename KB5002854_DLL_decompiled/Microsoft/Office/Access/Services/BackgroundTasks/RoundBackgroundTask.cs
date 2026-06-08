using System;

namespace Microsoft.Office.Access.Services.BackgroundTasks;

internal sealed class RoundBackgroundTask : BackgroundTask, ITaskSite
{
	private TimeSpan m_roundSpan;

	private IBackgroundTask m_backgroundTask;

	public IBackgroundTask Task => m_backgroundTask;

	public DateTime NextRun => base.TaskSite.NextRun;

	internal RoundBackgroundTask(IBackgroundTask taskToRun, TimeSpan roundSpan)
	{
		double num = (int)Math.Round(roundSpan.TotalSeconds);
		int num2 = (int)Math.Round(TimeSpan.FromDays(1.0).TotalSeconds);
		_ = (double)num2 / num;
		_ = (double)(int)((double)num2 / num);
		m_roundSpan = roundSpan;
		m_backgroundTask = taskToRun;
	}

	public override void SetSite(ITaskSite site)
	{
		base.SetSite(site);
		Task.SetSite(this);
		site.SetNextExecutionTime(CalculateNextRuntime());
	}

	public void SetNextExecutionTime(TimeSpan span)
	{
	}

	public void SetNextExecutionTime(DateTime time)
	{
	}

	public override void Execute()
	{
		Task.Execute();
		base.TaskSite.SetNextExecutionTime(CalculateNextRuntime());
	}

	internal DateTime CalculateNextRuntime()
	{
		DateTime dateTime = DateTime.UtcNow;
		if (dateTime < base.TaskSite.NextRun)
		{
			dateTime = base.TaskSite.NextRun + TimeSpan.FromSeconds(1.0);
		}
		TimeSpan timeSpan = TimeSpan.FromSeconds((int)dateTime.TimeOfDay.TotalSeconds / (int)m_roundSpan.TotalSeconds * (int)m_roundSpan.TotalSeconds) + m_roundSpan;
		return dateTime.Date + timeSpan;
	}
}
