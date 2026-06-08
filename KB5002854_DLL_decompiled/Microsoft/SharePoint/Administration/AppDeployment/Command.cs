namespace Microsoft.SharePoint.Administration.AppDeployment;

internal abstract class Command
{
	public string Name => GetType().Name;

	public abstract void Run();

	protected abstract void OnRun();
}
