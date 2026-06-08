namespace Microsoft.Office.Access.Services.BackgroundTasks;

internal abstract class BackgroundTask : IBackgroundTask
{
	private ITaskSite m_taskSite;

	internal ITaskSite TaskSite => m_taskSite;

	public virtual void SetSite(ITaskSite site)
	{
		m_taskSite = site;
	}

	public abstract void Execute();
}
