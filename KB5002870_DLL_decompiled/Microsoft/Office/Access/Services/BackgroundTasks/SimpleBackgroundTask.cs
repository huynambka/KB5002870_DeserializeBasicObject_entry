using System;

namespace Microsoft.Office.Access.Services.BackgroundTasks;

internal sealed class SimpleBackgroundTask : BackgroundTask
{
	private BackgroundTaskManager.PerformBackgroundTask m_callback;

	internal BackgroundTaskManager.PerformBackgroundTask Callback => m_callback;

	internal SimpleBackgroundTask(BackgroundTaskManager.PerformBackgroundTask callback)
	{
		m_callback = callback;
	}

	public override void Execute()
	{
		TimeSpan nextExecutionTime = Callback();
		base.TaskSite.SetNextExecutionTime(nextExecutionTime);
	}
}
