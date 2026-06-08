namespace Microsoft.Office.Project.Server.Events;

internal class TaskEventManager
{
	private ServerEventManager _manager;

	public TaskEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}
}
