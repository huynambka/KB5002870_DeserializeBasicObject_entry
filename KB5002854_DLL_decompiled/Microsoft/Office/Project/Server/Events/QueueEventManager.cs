namespace Microsoft.Office.Project.Server.Events;

internal class QueueEventManager
{
	private ServerEventManager _manager;

	public QueueEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}
}
