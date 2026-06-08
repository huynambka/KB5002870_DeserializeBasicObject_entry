namespace Microsoft.Office.Access.Server.BackgroundTasks;

internal interface IBackgroundTask
{
	void Execute();

	void SetSite(ITaskSite site);
}
