namespace Microsoft.Office.Access.Services.BackgroundTasks;

internal interface IBackgroundTask
{
	void Execute();

	void SetSite(ITaskSite site);
}
