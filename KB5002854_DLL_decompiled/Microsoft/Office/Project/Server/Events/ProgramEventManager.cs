namespace Microsoft.Office.Project.Server.Events;

internal class ProgramEventManager
{
	private ServerEventManager _manager;

	public ProgramEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}
}
