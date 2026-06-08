namespace Microsoft.Office.Project.Server.Events;

internal class ViewEventManager
{
	private ServerEventManager _manager;

	public ViewEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}
}
