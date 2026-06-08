namespace Microsoft.Office.Project.Server.Events;

internal class WinProjEventManager
{
	private ServerEventManager _manager;

	public WinProjEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}
}
