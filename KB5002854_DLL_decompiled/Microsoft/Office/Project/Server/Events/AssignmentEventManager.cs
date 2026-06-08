namespace Microsoft.Office.Project.Server.Events;

internal class AssignmentEventManager
{
	private ServerEventManager _manager;

	public AssignmentEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}
}
